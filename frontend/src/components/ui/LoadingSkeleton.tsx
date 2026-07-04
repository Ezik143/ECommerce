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
      <tr className={`border-b border-border-light ${className}`}>
        <td className="p-3 px-4"><div className="skeleton skeleton-sm" style={{ width: '5rem' }} /></td>
        <td className="p-3 px-4"><div className="skeleton skeleton-sm" style={{ width: '8rem' }} /></td>
        <td className="p-3 px-4"><div className="skeleton skeleton-sm" style={{ width: '4rem' }} /></td>
        <td className="p-3 px-4"><div className="skeleton skeleton-sm" style={{ width: '6rem' }} /></td>
        <td className="p-3 px-4"><div className="skeleton skeleton-sm" style={{ width: '5rem' }} /></td>
      </tr>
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