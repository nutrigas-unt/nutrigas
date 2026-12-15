import { NutrigasLogo } from './assets/NutrigasLogo';

const DEMO_MODULES = [
  { id: 'DEMO-01/02/03', title: 'Base BD, Autenticación DNI y Rutas por Rol', status: 'Listo para desarrollar' },
  { id: 'DEMO-04/05', title: 'Inscripción de Colaboradores y Aprobación Admin', status: 'Listo para desarrollar' },
  { id: 'DEMO-06/07/08/09', title: 'Calendario Lunes–Viernes, Cupos (2–3) y Paros', status: 'Listo para desarrollar' },
  { id: 'DEMO-10/11', title: 'Planilla Mobile-First del Biodigestor (sin fotos)', status: 'Listo para desarrollar' },
];

export default function App() {
  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col">
      <header className="border-b border-nutrigas-sky/20 px-6 py-4">
        <div className="max-w-5xl mx-auto flex items-center justify-between gap-4">
          <NutrigasLogo className="h-10" />
          <span className="text-xs font-medium px-3 py-1 rounded-full bg-nutrigas-lime/15 text-nutrigas-lime border border-nutrigas-lime/40">
            Base v0.4 · Entorno Local
          </span>
        </div>
      </header>

      <main className="flex-1 max-w-5xl w-full mx-auto px-6 py-12 space-y-8">
        <section className="space-y-4">
          <p className="text-nutrigas-sky text-sm font-medium uppercase tracking-wider">
            Quinta Agronómica · Universidad Nacional de Tucumán
          </p>
          <h1 className="font-display text-3xl sm:text-4xl font-bold text-white leading-tight">
            Plataforma de Gestión y Biodigestión{' '}
            <span className="text-nutrigas-lime">NUTRIGAS</span>
          </h1>
          <p className="text-white/80 max-w-2xl text-sm sm:text-base">
            Estructura base inicializada con React, Vite y Tailwind CSS v4 usando la identidad
            visual oficial. Selecciona una tarjeta en Trello y crea tu rama{' '}
            <code className="px-1.5 py-0.5 rounded bg-white/10 text-nutrigas-yellow text-xs">
              feature/...
            </code>{' '}
            desde <code className="px-1.5 py-0.5 rounded bg-white/10 text-nutrigas-sky text-xs">develop</code>.
          </p>
        </section>

        <section className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {DEMO_MODULES.map((mod) => (
            <div
              key={mod.id}
              className="rounded-xl border border-nutrigas-sky/25 bg-white/5 p-5 flex flex-col justify-between gap-3"
            >
              <div className="flex items-center justify-between gap-2">
                <span className="text-xs font-semibold text-nutrigas-navy bg-nutrigas-sky px-2.5 py-0.5 rounded-md">
                  {mod.id}
                </span>
                <span className="text-xs text-nutrigas-lime font-medium">{mod.status}</span>
              </div>
              <h2 className="font-medium text-white text-base">{mod.title}</h2>
            </div>
          ))}
        </section>
      </main>
    </div>
  );
}
