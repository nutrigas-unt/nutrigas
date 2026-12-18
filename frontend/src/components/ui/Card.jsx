export function Card({ title, subtitle, badge, children, className = '' }) {
  return (
    <section
      className={`rounded-2xl border border-nutrigas-sky/25 bg-white/5 p-4 sm:p-6 space-y-4 ${className}`}
    >
      {(title || subtitle || badge) && (
        <header className="flex flex-wrap items-start justify-between gap-2 border-b border-white/10 pb-3">
          <div className="space-y-0.5 min-w-0">
            {title && (
              <h2 className="font-display text-lg sm:text-xl font-bold text-white">{title}</h2>
            )}
            {subtitle && <p className="text-xs text-white/70">{subtitle}</p>}
          </div>
          {badge && (
            <span className="text-xs font-semibold px-2.5 py-1 rounded-lg bg-nutrigas-sky/20 text-nutrigas-sky shrink-0">
              {badge}
            </span>
          )}
        </header>
      )}
      {children}
    </section>
  );
}