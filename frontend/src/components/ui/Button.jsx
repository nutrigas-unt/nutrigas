const VARIANTS = {
  primary: 'bg-nutrigas-lime text-nutrigas-navy font-semibold hover:brightness-105',
  secondary: 'border border-nutrigas-sky/40 text-nutrigas-sky hover:bg-nutrigas-sky/10',
  warning: 'bg-nutrigas-yellow text-nutrigas-navy font-semibold hover:brightness-105',
  danger: 'border border-red-400/60 bg-red-500/15 text-red-200 hover:bg-red-500/25',
  ghost: 'border border-white/25 text-white hover:bg-white/10',
};

const SIZES = {
  sm: 'px-3 py-1.5 text-xs',
  md: 'px-4 py-2.5 text-sm',
  lg: 'px-5 py-3 text-base',
};

export function Button({
  children,
  variant = 'primary',
  size = 'md',
  fullWidth = false,
  className = '',
  type = 'button',
  ...props
}) {
  return (
    <button
      type={type}
      className={`rounded-xl transition cursor-pointer disabled:opacity-40 disabled:cursor-not-allowed ${
        VARIANTS[variant] || VARIANTS.primary
      } ${SIZES[size] || SIZES.md} ${fullWidth ? 'w-full' : ''} ${className}`}
      {...props}
    >
      {children}
    </button>
  );
}