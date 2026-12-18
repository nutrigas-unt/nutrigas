import logoIcono from './logo-nutrigas.png';

export function NutrigasLogo({ className = 'h-10' }) {
  return (
    <div className={`inline-flex items-center gap-3 ${className}`}>
      <img
        src={logoIcono}
        alt="Ícono NUTRIGAS"
        className="h-full w-auto object-contain rounded-xl"
      />
      <span className="font-display text-2xl font-bold tracking-wide">
        <span className="text-white">NUTRI</span>
        <span className="text-nutrigas-yellow">GAS</span>
      </span>
    </div>
  );
}
