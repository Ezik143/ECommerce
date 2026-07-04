import { useState, useEffect, useCallback, useReducer } from 'react';
import { useSearchParams } from 'react-router-dom';
import { XMarkIcon } from '@heroicons/react/20/solid';
import { productApi } from '../services/productApi';
import { useCart } from '../hooks/useCart';
import { useUserProfile } from '../hooks/useUserProfile';
import { ProductCard } from '../components/ui/ProductCard';
import { EmptyState } from '../components/ui/EmptyState';
import { LoadingSkeleton } from '../components/ui/LoadingSkeleton';
import { CategoryTree } from '../components/CategoryTree';
import type { ProductResponse } from '../types/api';

interface ProductListState {
  products: ProductResponse[];
  loading: boolean;
  error: string | null;
}

const initialProductListState: ProductListState = {
  products: [], loading: true, error: null,
};

function productListReducer(state: ProductListState, action: Partial<ProductListState>): ProductListState {
  return { ...state, ...action };
}

export const ProductsPage = () => {
  const { profile } = useUserProfile();
  const { addToCart, loading: cartLoading } = useCart();
  const [searchParams, setSearchParams] = useSearchParams();

  const [{ products, loading, error }, dispatch] = useReducer(productListReducer, initialProductListState);
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedCategory, setSelectedCategory] = useState<number | null>(
    () => {
      const catId = searchParams.get('categoryId');
      return catId ? parseInt(catId) : null;
    }
  );
  const [debouncedSearch, setDebouncedSearch] = useState('');

  const fetchData = useCallback(async () => {
    try {
      dispatch({ loading: true, error: null });
      const productsData = await productApi.getAll(selectedCategory ?? undefined);
      dispatch({ products: productsData, loading: false });
    } catch {
      dispatch({ error: 'Failed to load products', loading: false });
    }
  }, [selectedCategory]);

  useEffect(() => {
    fetchData();
  }, [fetchData]);

  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(searchQuery);
    }, 300);
    return () => clearTimeout(timer);
  }, [searchQuery]);

  const filteredProducts = products.filter((product) => {
    const matchesSearch = product.name.toLowerCase().includes(debouncedSearch.toLowerCase()) ||
      product.description?.toLowerCase().includes(debouncedSearch.toLowerCase());
    const matchesCategory = selectedCategory === null || product.categoryId === selectedCategory;
    return matchesSearch && matchesCategory;
  });

  const isCustomer = profile?.role === 'Customer';

  const handleCategoryChange = (categoryId: number | null) => {
    setSelectedCategory(categoryId);
    if (categoryId) {
      setSearchParams({ categoryId: String(categoryId) });
    } else {
      setSearchParams({});
    }
  };

  const clearFilters = () => {
    setSearchQuery('');
    handleCategoryChange(null);
  };

  const hasActiveFilters = searchQuery || selectedCategory !== null;

  if (loading) {
    return (
      <div className="flex gap-6">
        <div className="hidden md:block w-64 shrink-0">
          <LoadingSkeleton variant="text" />
        </div>
        <div className="flex-1">
          <h1 className="page-title mb-6">Products</h1>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {[...Array(8)].map((_, i) => (
              <LoadingSkeleton key={i} variant="product-card" />
            ))}
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="text-center py-12">
        <p className="text-error mb-4 font-medium">{error}</p>
        <button type="button" onClick={fetchData} className="btn btn-primary px-6 py-2 rounded-lg">Retry</button>
      </div>
    );
  }

  return (
    <div className="flex gap-6">
      <aside className="hidden md:block w-64 shrink-0">
        <CategoryTree activeCategoryId={selectedCategory} />
      </aside>
      <div className="flex-1 min-w-0">
        <div className="flex flex-col gap-4 mb-8">
          <h1 className="page-title mb-0">Products</h1>
          <div className="flex flex-col sm:flex-row gap-3 items-center">
            <div className="relative flex-1 w-full group">
                <input
                  type="text"
                  value={searchQuery}
                  onChange={(e: React.ChangeEvent<HTMLInputElement>) => setSearchQuery(e.target.value)}
                  placeholder="Search products..."
                  aria-label="Search products"
                  className="input w-full pl-4 pr-10 py-2.5 bg-bg-secondary border border-border rounded-lg text-text-primary outline-none focus:border-accent-gold focus:ring-2 focus:ring-accent-gold/20 transition-all"
                />
              {searchQuery && (
                <button 
                  type="button"
                  onClick={() => setSearchQuery('')}
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-text-muted hover:text-text-primary transition-colors"
                >
                  <XMarkIcon className="w-5 h-5" />
                </button>
              )}
            </div>
            {hasActiveFilters && (
              <button 
                type="button" 
                onClick={clearFilters} 
                className="whitespace-nowrap px-4 py-2.5 text-sm font-medium border border-border text-text-secondary hover:text-text-primary hover:bg-bg-elevated rounded-lg transition-all"
              >
                Clear Filters
              </button>
            )}
          </div>
        </div>

        {filteredProducts.length === 0 ? (
          <EmptyState
            type="products"
            onAction={clearFilters}
            actionLabel={hasActiveFilters ? 'Clear Filters' : undefined}
          />
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
            {filteredProducts.map((product: ProductResponse, i: number) => (
              <div key={product.productId} className={`animate-fade-in-up stagger-${(i % 8) + 1}`}>
                <ProductCard
                  product={product}
                  onAddToCart={() => addToCart(product.productId)}
                  showAddToCart={isCustomer}
                  isAdding={cartLoading}
                />
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};