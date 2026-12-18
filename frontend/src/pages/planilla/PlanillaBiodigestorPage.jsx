import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { NutrigasLogo } from '../../assets/NutrigasLogo';
import { Alert, Button, Card, Input } from '../../components/ui';
import { COLABORADORES_DEMO } from '../../services/turnosService';
import { crearPlanilla, getPlanillas } from '../../services/planillasService';

function getTodayISO() {
  const now = new Date();
  return `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, '0')}-${String(
    now.getDate()
  ).padStart(2, '0')}`;
}

export default function PlanillaBiodigestorPage() {
  const { user, token, logout } = useAuth();
  const isAdmin = user?.rol === 'admin-general' || user?.rol === 'admin-informatico';
  const backPath = isAdmin ? '/admin' : '/colaborador';

  const listaAsistencia =
    user?.dni && !COLABORADORES_DEMO.some((c) => c.dni === user.dni)
      ? [{ dni: user.dni, nombre: user.nombre }, ...COLABORADORES_DEMO]
      : COLABORADORES_DEMO;

  const [fecha, setFecha] = useState(getTodayISO());
  const [kilosResiduos, setKilosResiduos] = useState('');
  const [litrosBiol, setLitrosBiol] = useState('');
  const [ph, setPh] = useState('');
  const [temperatura, setTemperatura] = useState('');
  const [observaciones, setObservaciones] = useState('');
  const [presentes, setPresentes] = useState(() => (user?.dni ? [user.dni] : []));

  const [fieldErrors, setFieldErrors] = useState({});
  const [feedback, setFeedback] = useState({ variant: '', text: '' });
  const [saving, setSaving] = useState(false);
  const [historial, setHistorial] = useState([]);

  useEffect(() => {
    getPlanillas(token)
      .then((data) => setHistorial(Array.isArray(data) ? data : []))
      .catch(() => {});
  }, [token]);

  function toggleAsistencia(dni) {
    setPresentes((prev) =>
      prev.includes(dni) ? prev.filter((item) => item !== dni) : [...prev, dni]
    );
  }

  function validateForm() {
    const errors = {};
    const kg = Number(kilosResiduos);
    const biol = Number(litrosBiol);
    const phVal = Number(ph);
    const tempVal = Number(temperatura);

    if (!fecha) errors.fecha = 'Indicá la fecha de la carga.';
    if (kilosResiduos === '' || Number.isNaN(kg) || kg < 0) {
      errors.kilosResiduos = 'Ingresá un valor mayor o igual a 0.';
    }
    if (litrosBiol === '' || Number.isNaN(biol) || biol < 0) {
      errors.litrosBiol = 'Ingresá un valor mayor o igual a 0.';
    }
    if (ph === '' || Number.isNaN(phVal) || phVal < 0 || phVal > 14) {
      errors.ph = 'El pH debe estar entre 0 y 14.';
    }
    if (temperatura === '' || Number.isNaN(tempVal) || tempVal < -10 || tempVal > 80) {
      errors.temperatura = 'Ingresá una temperatura válida (-10 a 80 °C).';
    }
    if (presentes.length === 0) {
      errors.asistencia = 'Marcá al menos un colaborador presente en el turno.';
    }

    setFieldErrors(errors);
    return Object.keys(errors).length === 0;
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setFeedback({ variant: '', text: '' });

    if (!validateForm()) {
      setFeedback({
        variant: 'error',
        text: 'Revisá los campos marcados antes de guardar la planilla.',
      });
      return;
    }

    setSaving(true);
    try {
      const asistentesNombres = presentes.map((dni) => {
        if (dni === user?.dni) return `${user.nombre} (${dni})`;
        const found = COLABORADORES_DEMO.find((c) => c.dni === dni);
        return found ? `${found.nombre} (${dni})` : dni;
      });

      const payload = {
        fecha,
        kilosResiduos: Number(kilosResiduos),
        litrosBiol: Number(litrosBiol),
        ph: Number(ph),
        temperatura: Number(temperatura),
        asistencia: asistentesNombres,
        observaciones: observaciones.trim(),
        cargadoPor: user?.nombre || 'Usuario',
      };

      const updated = await crearPlanilla(payload, token);
      if (Array.isArray(updated)) {
        setHistorial(updated);
      }

      setKilosResiduos('');
      setLitrosBiol('');
      setPh('');
      setTemperatura('');
      setObservaciones('');
      setFieldErrors({});
      setFeedback({
        variant: 'success',
        text: `Planilla del ${fecha} guardada correctamente.`,
      });
    } catch (err) {
      setFeedback({
        variant: 'error',
        text: err.message || 'No se pudo guardar la planilla.',
      });
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col overflow-x-hidden">
      <header className="border-b border-nutrigas-sky/20 px-4 sm:px-6 py-3.5 sticky top-0 bg-nutrigas-navy/95 backdrop-blur z-10">
        <div className="max-w-3xl mx-auto flex flex-wrap items-center justify-between gap-2">
          <Link to={backPath} className="flex items-center gap-2">
            <NutrigasLogo className="h-8 sm:h-9" />
          </Link>

          <div className="flex items-center gap-3 text-xs sm:text-sm">
            <Link to={backPath} className="text-nutrigas-sky hover:underline">
              ← Panel
            </Link>
            <Button variant="ghost" size="sm" onClick={logout}>
              Salir
            </Button>
          </div>
        </div>
      </header>

      <main className="flex-1 max-w-3xl w-full mx-auto px-4 sm:px-6 py-6 space-y-6">
        <div className="space-y-1">
          <h1 className="font-display text-2xl sm:text-3xl font-bold text-white">
            Planilla del Biodigestor
          </h1>
          <p className="text-xs sm:text-sm text-white/75">
            Carga rápida de campo (solo datos numéricos y texto, sin carga de fotos).
          </p>
        </div>

        {feedback.text && (
          <Alert variant={feedback.variant}>{feedback.text}</Alert>
        )}

        <Card
          title="Nuevo registro diario"
          subtitle="Completá las mediciones tomadas junto al biodigestor."
          badge="Mobile-first"
        >
          <form onSubmit={handleSubmit} className="space-y-5" noValidate>
            <Input
              id="fecha"
              label="Fecha del registro"
              type="date"
              value={fecha}
              onChange={(e) => setFecha(e.target.value)}
              error={fieldErrors.fecha}
            />

            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <Input
                id="kilosResiduos"
                label="Kilos de residuos cargados"
                type="number"
                inputMode="decimal"
                step="0.1"
                min="0"
                placeholder="Ej. 12.5"
                unit="kg"
                value={kilosResiduos}
                onChange={(e) => setKilosResiduos(e.target.value)}
                error={fieldErrors.kilosResiduos}
              />

              <Input
                id="litrosBiol"
                label="Litros de biol cosechados"
                type="number"
                inputMode="decimal"
                step="0.1"
                min="0"
                placeholder="Ej. 8.0"
                unit="L"
                value={litrosBiol}
                onChange={(e) => setLitrosBiol(e.target.value)}
                error={fieldErrors.litrosBiol}
              />

              <Input
                id="ph"
                label="Nivel de pH"
                type="number"
                inputMode="decimal"
                step="0.1"
                min="0"
                max="14"
                placeholder="Ej. 7.1"
                unit="pH"
                helperText="Rango óptimo habitual: 6.5 a 7.5"
                value={ph}
                onChange={(e) => setPh(e.target.value)}
                error={fieldErrors.ph}
              />

              <Input
                id="temperatura"
                label="Temperatura"
                type="number"
                inputMode="decimal"
                step="0.1"
                placeholder="Ej. 28.5"
                unit="°C"
                value={temperatura}
                onChange={(e) => setTemperatura(e.target.value)}
                error={fieldErrors.temperatura}
              />
            </div>

            {/* Asistencia del turno */}
            <div className="space-y-2">
              <p className="text-xs font-medium text-nutrigas-sky">
                Asistencia de colaboradores presentes
              </p>
              <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
                {listaAsistencia.map((colab) => {
                  const checked = presentes.includes(colab.dni);
                  return (
                    <label
                      key={colab.dni}
                      className={`flex items-center gap-3 rounded-xl border px-3.5 py-3 text-xs sm:text-sm cursor-pointer transition ${
                        checked
                          ? 'border-nutrigas-lime bg-nutrigas-lime/15 text-white'
                          : 'border-white/15 bg-nutrigas-navy/60 text-white/75'
                      }`}
                    >
                      <input
                        type="checkbox"
                        checked={checked}
                        onChange={() => toggleAsistencia(colab.dni)}
                        className="accent-[#CBEA3B] w-4 h-4 shrink-0"
                      />
                      <span className="truncate">
                        {colab.nombre} <span className="text-white/50">({colab.dni})</span>
                      </span>
                    </label>
                  );
                })}
              </div>
              {fieldErrors.asistencia && (
                <p className="text-xs text-red-300">{fieldErrors.asistencia}</p>
              )}
            </div>

            {/* Observaciones de texto */}
            <div className="space-y-1.5">
              <label
                htmlFor="observaciones"
                className="block text-xs font-medium text-nutrigas-sky"
              >
                Observaciones (opcional)
              </label>
              <textarea
                id="observaciones"
                rows={3}
                value={observaciones}
                onChange={(e) => setObservaciones(e.target.value)}
                placeholder="Ej. Sin novedades, presión de gas estable..."
                className="w-full rounded-xl bg-nutrigas-navy/80 border border-nutrigas-sky/30 px-3.5 py-2.5 text-base sm:text-sm text-white placeholder:text-white/40 focus:outline-none focus:border-nutrigas-lime"
              />
            </div>

            <Button type="submit" fullWidth size="lg" disabled={saving}>
              {saving ? 'Guardando registro...' : 'Guardar planilla'}
            </Button>
          </form>
        </Card>

        {/* Últimos registros cargados */}
        {historial.length > 0 && (
          <Card
            title="Registros recientes"
            subtitle="Últimas cargas guardadas en esta sesión."
            badge={`${historial.length}`}
          >
            <ul className="space-y-3">
              {historial.slice(0, 5).map((item) => (
                <li
                  key={item.id}
                  className="rounded-xl border border-white/10 bg-nutrigas-navy/70 p-3.5 text-xs space-y-1.5"
                >
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <span className="font-semibold text-nutrigas-lime">{item.fecha}</span>
                    <span className="text-white/60">Cargado por {item.cargadoPor}</span>
                  </div>
                  <div className="flex flex-wrap gap-x-4 gap-y-1 text-white/90">
                    <span>Residuos: <strong>{item.kilosResiduos} kg</strong></span>
                    <span>Biol: <strong>{item.litrosBiol} L</strong></span>
                    <span>pH: <strong>{item.ph}</strong></span>
                    <span>Temp: <strong>{item.temperatura} °C</strong></span>
                  </div>
                  <p className="text-white/70">
                    Presentes: {(item.asistencia || []).join(', ')}
                  </p>
                  {item.observaciones && (
                    <p className="text-white/60 italic">"{item.observaciones}"</p>
                  )}
                </li>
              ))}
            </ul>
          </Card>
        )}
      </main>
    </div>
  );
}