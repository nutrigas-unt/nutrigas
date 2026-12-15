export function NutrigasLogo({ className = 'h-10' }) {
  return (
    <div className={`inline-flex items-center gap-3 ${className}`}>
      <svg
        viewBox="0 0 48 48"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className="h-full w-auto"
        aria-hidden="true"
      >
        <rect width="48" height="48" rx="12" fill="#061A33" stroke="#8BC8F5" strokeWidth="1.5" />
        <path
          d="M24 9C16.5 15.2 13 21.8 13 27.5C13 33.8 17.9 39 24 39C30.1 39 35 33.8 35 27.5C35 21.8 31.5 15.2 24 9Z"
          fill="#CBEA3B"
        />
        <path
          d="M24 19C20.5 22.8 19 26.2 19 29.2C19 32.1 21.2 34.5 24 34.5C26.8 34.5 29 32.1 29 29.2C29 26.2 27.5 22.8 24 19Z"
          fill="#F4D44D"
        />
      </svg>
      <span className="font-display text-2xl font-bold tracking-wide">
        <span className="text-white">NUTRI</span>
        <span className="text-nutrigas-yellow">GAS</span>
      </span>
    </div>
  );
}
