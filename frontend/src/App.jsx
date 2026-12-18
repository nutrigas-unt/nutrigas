import { Link } from 'react-router-dom';

const DEMO_MODULES = [
  { id: 'DEMO-01/02/03', title: 'Base BD, Autenticación DNI y Rutas por Rol', status: 'En desarrollo' },
  { id: 'DEMO-04/05', title: 'Inscripción de Colaboradores y Aprobación Admin', status: 'Listo para desarrollar' },
  { id: 'DEMO-06/07/08/09', title: 'Calendario Lunes–Viernes, Cupos (2–3) y Paros', status: 'Listo para desarrollar' },
  { id: 'DEMO-10/11', title: 'Planilla Mobile-First del Biodigestor (sin fotos)', status: 'Listo para desarrollar' },
];

export default function App() {
  return (
    <div className="max-w-5xl w-full mx-auto px-4 sm:px-6 py-10 sm:py-12 space-y-8">
      <section className="space-y-4">
        <p className="text-nutrigas-sky text-xs sm:text-sm font-medium uppercase tracking-wider">
          Quinta Agronómica · Universidad Nacional de Tucumán
        </p>
        <h1 className="font-display text-3xl sm:text-4xl font-bold text-white leading-tight">
          Plataforma de Gestión y Biodigestión{' '}
          <span className="text-nutrigas-lime">NUTRIGAS</span>
        </h1>
        <p className="text-white/80 max-w-2xl text-sm sm:text-base">
          Cascarón funcional para la DEMO con identidad visual oficial, cliente HTTP, contexto de
          sesión y protección de rutas por rol.
        </p>
        <div className="flex flex-wrap gap-3 pt-2">
          <Link
            to="/login"
            className="px-4 py-2 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold text-sm hover:brightness-105 transition"
          >
            Ingresar a la plataforma
          </Link>
          <Link
            to="/simulador"
            className="px-4 py-2 rounded-lg border border-nutrigas-sky/40 text-nutrigas-sky font-medium text-sm hover:bg-nutrigas-sky/10 transition"
          >
            Ver apartado Simulador
          </Link>
        </div>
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
    </div>
  );
}
