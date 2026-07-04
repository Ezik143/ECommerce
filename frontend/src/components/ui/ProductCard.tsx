import { Link } from 'react-router-dom';
import type { ProductResponse } from '../../types/api';

interface ProductCardProps {
  product: ProductResponse;
  onAddToCart?: (productId: number) => void;
  showAddToCart?: boolean;
  isAdding?: boolean;
  variant?: 'catalog' | 'seller';
}

export const ProductCard = ({
  product,
  onAddToCart,
  showAddToCart = true,
  isAdding = false,
  variant = 'catalog',
}: ProductCardProps) => {
  const imageUrl = product.imageUrl || 'https://via.placeholder.com/300x200?text=No+Image';

  return (
    <div className="group relative flex flex-col h-full bg-bg-card border border-border rounded-xl overflow-hidden transition-all duration-300 hover:-translate-y-1 hover:shadow-lg hover:border-accent-gold/30 animate-fade-in-up">
      <Link to={`/products/${product.productId}`} className="relative aspect-[4/3] overflow-hidden bg-bg-secondary">
        <img 
          src={imageUrl} 
          alt={product.name} 
          loading="lazy" 
          className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-110"
        />
        <div className="absolute inset-0 bg-gradient-to-t from-canvas/60 to-transparent opacity-0 group-hover:opacity-100 transition-opacity duration-300" />
        
        <div className="absolute top-3 right-3 flex flex-col gap-2">
          {variant === 'seller' && product.stockQuantity < 10 && product.stockQuantity > 0 && (
            <span className="px-2 py-1 rounded-full text-[10px] font-bold bg-yellow-500/20 text-yellow-500 border border-yellow-500/30 backdrop-blur-md">
              Low Stock: {product.stockQuantity}
            </span>
          )}
          {variant === 'seller' && product.stockQuantity === 0 && (
            <span className="px-2 py-1 rounded-full text-[10px] font-bold bg-red-500/20 text-red-500 border border-red-500/30 backdrop-blur-md">
              Out of Stock
            </span>
          )}
        </div>
      </Link>

      <div className="p-4 flex flex-col flex-1">
        <div className="flex justify-between items-start gap-2 mb-1">
          <h3 className="font-heading text-base text-text-primary line-clamp-2 leading-tight group-hover:text-accent-gold transition-colors">
            {product.name}
          </h3>
          {variant === 'seller' && (
            <span className="text-[10px] text-text-muted whitespace-nowrap opacity-60">
              #{product.productId}
            </span>
          )}
        </div>

        <p className="text-xs text-text-muted line-clamp-2 mb-4 flex-1 italic">
          {product.description || 'No description available'}
        </p>

        <div className="flex items-end justify-between mb-4">
          <div className="font-heading text-xl text-accent-gold">
            ${product.price.toFixed(2)}
          </div>
          <div className="text-[10px] text-text-muted uppercase tracking-wider font-medium">
            {product.categoryName}
          </div>
        </div>

        {showAddToCart && onAddToCart && (
          <button 
            type="button"
            onClick={() => onAddToCart(product.productId)}
            disabled={isAdding || product.stockQuantity === 0}
            className="w-full py-2.5 px-4 rounded-lg text-sm font-medium transition-all duration-200 
                       bg-accent-gold text-canvas hover:bg-brand-hover active:scale-[0.98] 
                       disabled:opacity-40 disabled:cursor-not-allowed disabled:active:scale-100
                       flex items-center justify-center gap-2 shadow-sm"
          >
            {isAdding ? (
              <>
                <div className="w-3 h-3 border-2 border-canvas/30 border-t-canvas rounded-full animate-spin" />
                Adding...
              </>
            ) : (
              product.stockQuantity === 0 ? 'Out of Stock' : 'Add to Cart'
            )}
          </button>
        )}
      </div>
    </div>
  );
};