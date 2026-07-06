interface LoadingSkeletonProps {
  variant?: 'card' | 'table-row' | 'product-card' | 'text';
  className?: string;
  width?: string;
}

export const LoadingSkeleton = ({ variant = 'card', className = '', width }: LoadingSkeletonProps) => {
  if (variant === 'product-card') {
    return (
      <div className={`flex flex-col bg-bg-card border border-border rounded-xl overflow-hidden ${className}`}>
        <div className="skeleton skeleton-image" />
        <div className="p-4 flex flex-col gap-2.5">
          <div className="skeleton skeleton-md" style={{ width: '75%' }} />
          <div className="skeleton skeleton-sm" style={{ width: '50%' }} />
          <div className="skeleton skeleton-sm" style={{ width: '33%' }} />
          <div className="skeleton skeleton-md" style={{ width: '25%', marginTop: '0.5rem' }} />
        </div>
      </div>
    );
  }

  if (variant === 'text') {
    return <div className={className}><div className="skeleton skeleton-sm" style={{ width: width || '60%' }} /></div>;
  }

  if (variant === 'table-row') {
    return (
      <div className={`flex border-b border-border-light ${className}`}>
        <div className="p-3 px-4 flex-1"><div className="skeleton skeleton-sm" style={{ width: '5rem' }} /></div>
        <div className="p-3 px-4 w-24 text-right"><div className="skeleton skeleton-sm" style={{ width: '4rem', marginLeft: 'auto' }} /></div>
        <div className="p-3 px-4 w-32 text-center"><div className="skeleton skeleton-sm" style={{ width: '3rem', margin: '0 auto' }} /></div>
        <div className="p-3 px-4 w-24 text-right"><div className="skeleton skeleton-sm" style={{ width: '4rem', marginLeft: 'auto' }} /></div>
        <div className="p-3 px-4 w-20"><div className="skeleton skeleton-sm" style={{ width: '2rem' }} /></div>
      </div>
    );
  }

  return (
    <div className={`card flex flex-col gap-2 ${className}`}>
      <div className="skeleton skeleton-md" style={{ width: '75%' }} />
      <div className="skeleton skeleton-sm" style={{ width: '50%' }} />
      <div className="skeleton skeleton-sm" style={{ width: '33%' }} />
    </div>
  );
};