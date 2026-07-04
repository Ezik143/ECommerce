import { Link } from 'react-router-dom';
import { ChevronRightIcon } from '@heroicons/react/20/solid';

interface CategoryBreadcrumbProps {
  categoryId: number;
  categoryName?: string;
}

export const CategoryBreadcrumb = ({ categoryName }: CategoryBreadcrumbProps) => {
  return (
    <nav style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', fontSize: 'var(--text-caption)', color: 'var(--text-muted)', flexWrap: 'wrap' }}>
      <Link to="/products" style={{ color: 'var(--text-muted)', textDecoration: 'none' }}>
        All Products
      </Link>
      {categoryName && (
        <span style={{ display: 'flex', alignItems: 'center', gap: '0.25rem' }}>
          <ChevronRightIcon style={{ width: '0.875rem', height: '0.875rem' }} />
          <span style={{ color: 'var(--text-primary)', fontWeight: 500 }}>{categoryName}</span>
        </span>
      )}
    </nav>
  );
};