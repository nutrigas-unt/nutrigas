export function Input({
  label,
  id,
  unit,
  helperText,
  error,
  className = '',
  ...props
}) {
  return (
    <div className={`space-y-1.5 min-w-0 ${className}`}>
      {label && (
        <label htmlFor={id} className="block text-xs font-medium text-nutrigas-sky">
          {label}
        </label>
      )}

      <div className="relative flex items-center">
        <input
          id={id}
          className={`w-full min-w-0 rounded-xl bg-nutrigas-navy/80 border px-3.5 py-3 text-base sm:text-sm text-white placeholder:text-white/40 focus:outline-none transition ${
            unit ? 'pr-12' : ''
          } ${
            error
              ? 'border-red-400 focus:border-red-300'
              : 'border-nutrigas-sky/30 focus:border-nutrigas-lime'
          }`}
          {...props}
        />
        {unit && (
          <span className="absolute right-3.5 text-xs font-semibold text-white/60 pointer-events-none">
            {unit}
          </span>
        )}
      </div>

      {error ? (
        <p className="text-xs text-red-300">{error}</p>
      ) : (
        helperText && <p className="text-[11px] text-white/55">{helperText}</p>
      )}
    </div>
  );
}