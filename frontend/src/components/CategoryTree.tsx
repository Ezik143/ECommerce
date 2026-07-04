import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { categoryApi } from '../services/categoryApi';
import type { CategoryResponse } from '../types/api';

interface CategoryTreeProps {
  activeCategoryId?: number | null;
  collapsed?: boolean;
}

export const CategoryTree = ({ activeCategoryId = null, collapsed = false }: CategoryTreeProps) => {
  const [categories, setCategories] = useState<CategoryResponse[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    categoryApi.getAll()
      .then(setCategories)
      .catch(() => {})
      .finally(() => setLoading(false));
  }, []);

  if (loading) {
    return (
      <div style={{ padding: '0.5rem', color: 'var(--text-secondary)', fontSize: 'var(--text-caption)' }}>
        Loading categories...
      </div>
    );
  }

  if (collapsed) return null;

  return (
    <nav style={{ display: 'flex', flexDirection: 'column' }}>
      <div style={{ padding: '0.5rem 0.5rem 0.25rem', fontSize: 'var(--text-xs)', fontWeight: 600, color: 'var(--text-secondary)', textTransform: 'uppercase', letterSpacing: '0.05em' }}>
        Categories
      </div>
      {categories.map((cat) => {
        const isActive = cat.categoryId === activeCategoryId;
        return (
          <div key={cat.categoryId}>
            <div
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: '0.25rem',
                padding: '0.375rem 0.5rem',
                paddingLeft: '0.5rem',
                borderRadius: 'var(--radius-sm)',
                cursor: 'pointer',
                transition: 'background 0.15s, color 0.15s',
                background: isActive ? 'var(--color-brand-light)' : 'transparent',
                color: isActive ? 'var(--accent-gold)' : 'var(--text-secondary)',
                fontWeight: isActive ? 600 : 400,
                fontSize: 'var(--text-caption)',
              }}
              onMouseEnter={(e) => { if (!isActive) e.currentTarget.style.background = 'rgba(128,128,128,0.06)'; }}
              onMouseLeave={(e) => { if (!isActive) e.currentTarget.style.background = 'transparent'; }}
            >
              <Link
                to={`/categories/${cat.slug}`}
                style={{ textDecoration: 'none', color: 'inherit', flex: 1, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}
              >
                {cat.name}
              </Link>
            </div>
          </div>
        );
      })}
    </nav>
  );
};