const ALERT_STYLES = {
  success: 'bg-nutrigas-lime/15 border-nutrigas-lime/50 text-nutrigas-lime',
  error: 'bg-red-500/15 border-red-400/50 text-red-200',
  warning: 'bg-nutrigas-yellow/15 border-nutrigas-yellow/50 text-nutrigas-yellow',
  info: 'bg-nutrigas-sky/15 border-nutrigas-sky/40 text-nutrigas-sky',
};

export function Alert({ variant = 'info', title, children, className = '' }) {
  return (
    <div
      role="alert"
      className={`rounded-xl border px-4 py-3 text-xs sm:text-sm space-y-1 ${
        ALERT_STYLES[variant] || ALERT_STYLES.info
      } ${className}`}
    >
      {title && <p className="font-semibold">{title}</p>}
      <div>{children}</div>
    </div>
  );
}