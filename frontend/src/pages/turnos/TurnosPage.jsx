import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import { NutrigasLogo } from '../../assets/NutrigasLogo';
import CalendarioTurnos from '../../components/CalendarioTurnos';
import {
  COLABORADORES_DEMO,
  cancelarTurno,
  getTurnosMes,
  moverColaboradorTurno,
  reservarTurno,
  toggleParoDia,
} from '../../services/turnosService';

export default function TurnosPage() {
  const { user, token, logout } = useAuth();
  const isAdmin = user?.rol === 'admin-general' || user?.rol === 'admin-informatico';

  const today = new Date();
  const [year, setYear] = useState(today.getFullYear());
  const [month, setMonth] = useState(today.getMonth());
  const [diasData, setDiasData] = useState({});
  const [selectedDate, setSelectedDate] = useState('');
  const [feedback, setFeedback] = useState({ type: '', text: '' });

  // Estados exclusivos de Admin
  const [selectedColabDni, setSelectedColabDni] = useState(COLABORADORES_DEMO[0].dni);
  const [paroMotivo, setParoMotivo] = useState('');
  const [moveTargetDate, setMoveTargetDate] = useState('');

  useEffect(() => {
    getTurnosMes(year, month + 1, token)
      .then((data) => setDiasData(data || {}))
      .catch((err) => setFeedback({ type: 'error', text: err.message }));
  }, [year, month, token]);

  function handleChangeMonth(delta) {
    const next = new Date(year, month + delta, 1);
    setYear(next.getFullYear());
    setMonth(next.getMonth());
    setSelectedDate('');
  }

  function showMessage(type, text) {
    setFeedback({ type, text });
  }

  const selectedInfo = selectedDate
    ? diasData[selectedDate] || { cupoMax: 3, colaboradores: [], paro: null }
    : null;

  const isBookedByMe = Boolean(
    selectedInfo && user?.dni && selectedInfo.colaboradores.some((c) => c.dni === user.dni)
  );

  // Lista de paros activos para mostrar banner de aviso
  const parosActivos = Object.entries(diasData)
    .filter(([, info]) => info?.paro?.activo)
    .sort(([a], [b]) => a.localeCompare(b));

  async function handleReservarPropio() {
    try {
      const updated = await reservarTurno(
        selectedDate,
        { dni: user.dni, nombre: user.nombre },
        token
      );
      setDiasData({ ...updated });
      showMessage('ok', `Turno reservado para el ${selectedDate}.`);
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  async function handleCancelarPropio() {
    try {
      const updated = await cancelarTurno(selectedDate, user.dni, token);
      setDiasData({ ...updated });
      showMessage('ok', `Te diste de baja del turno del ${selectedDate}.`);
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  async function handleAdminAgregar() {
    const colab = COLABORADORES_DEMO.find((c) => c.dni === selectedColabDni);
    if (!colab) return;
    try {
      const updated = await reservarTurno(selectedDate, colab, token);
      setDiasData({ ...updated });
      showMessage('ok', `${colab.nombre} asignado al ${selectedDate}.`);
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  async function handleAdminQuitar(dni) {
    try {
      const updated = await cancelarTurno(selectedDate, dni, token);
      setDiasData({ ...updated });
      showMessage('ok', 'Colaborador removido del turno.');
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  async function handleAdminMover(colab) {
    if (!moveTargetDate) {
      showMessage('error', 'Elegí una fecha destino para mover el turno.');
      return;
    }
    try {
      const updated = await moverColaboradorTurno(selectedDate, moveTargetDate, colab, token);
      setDiasData({ ...updated });
      setMoveTargetDate('');
      showMessage('ok', `${colab.nombre} fue movido al ${moveTargetDate}.`);
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  async function handleToggleParo(activar) {
    try {
      const updated = await toggleParoDia(selectedDate, activar, paroMotivo, token);
      setDiasData({ ...updated });
      setParoMotivo('');
      showMessage(
        'ok',
        activar ? `Día ${selectedDate} marcado como PARO.` : `Paro levantado para el ${selectedDate}.`
      );
    } catch (err) {
      showMessage('error', err.message);
    }
  }

  return (
    <div className="min-h-screen bg-nutrigas-navy text-white flex flex-col">
      <header className="border-b border-nutrigas-sky/20 px-4 sm:px-6 py-4">
        <div className="max-w-6xl mx-auto flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <Link to={isAdmin ? '/admin' : '/colaborador'}>
              <NutrigasLogo className="h-9" />
            </Link>
            <span className="text-xs font-semibold px-2.5 py-0.5 rounded-full bg-nutrigas-sky/20 text-nutrigas-sky">
              {isAdmin ? 'Gestión de Turnos (Admin)' : 'Turnos Colaborador'}
            </span>
          </div>

          <div className="flex items-center gap-3 text-xs sm:text-sm">
            <Link
              to={isAdmin ? '/admin' : '/colaborador'}
              className="text-nutrigas-sky hover:underline"
            >
              ← Volver al panel
            </Link>
            <button
              type="button"
              onClick={logout}
              className="px-3 py-1.5 rounded-lg border border-white/25 hover:bg-white/10 transition cursor-pointer"
            >
              Cerrar sesión
            </button>
          </div>
        </div>
      </header>

      <main className="flex-1 max-w-6xl w-full mx-auto px-4 sm:px-6 py-6 sm:py-8 space-y-6">
        {/* Avisos de Paro */}
        {parosActivos.length > 0 && (
          <div className="rounded-xl border border-red-400/50 bg-red-500/15 p-4 space-y-1.5">
            <p className="text-xs font-bold uppercase tracking-wider text-red-200">
              Avisos de cancelación por paro
            </p>
            {parosActivos.map(([fecha, info]) => (
              <p key={fecha} className="text-xs sm:text-sm text-white/90">
                <strong className="text-red-200">{fecha}:</strong> {info.paro.motivo}
              </p>
            ))}
          </div>
        )}

        {/* Mensajes de feedback */}
        {feedback.text && (
          <div
            className={`rounded-xl px-4 py-3 text-xs sm:text-sm border ${
              feedback.type === 'error'
                ? 'bg-red-500/15 border-red-400/50 text-red-200'
                : 'bg-nutrigas-lime/15 border-nutrigas-lime/50 text-nutrigas-lime'
            }`}
          >
            {feedback.text}
          </div>
        )}

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 items-start">
          {/* Calendario */}
          <div className="lg:col-span-2">
            <CalendarioTurnos
              year={year}
              month={month}
              onChangeMonth={handleChangeMonth}
              diasData={diasData}
              selectedDate={selectedDate}
              onSelectDate={(dateKey) => {
                setSelectedDate(dateKey);
                setFeedback({ type: '', text: '' });
              }}
              currentUserDni={!isAdmin ? user?.dni : null}
            />
          </div>

          {/* Panel lateral de detalle y acciones */}
          <div className="rounded-2xl border border-nutrigas-sky/25 bg-white/5 p-5 space-y-4">
            {!selectedDate ? (
              <div className="text-center py-8 space-y-2">
                <p className="font-display text-lg font-bold text-white">Seleccioná un día hábil</p>
                <p className="text-xs text-white/70">
                  Hacé clic en cualquier día de lunes a viernes para ver los cupos (2 a 3) y
                  gestionar el turno.
                </p>
              </div>
            ) : (
              <>
                <div className="flex items-center justify-between border-b border-white/10 pb-3">
                  <div>
                    <p className="text-xs text-nutrigas-sky">Fecha seleccionada</p>
                    <h3 className="font-display text-xl font-bold text-white">{selectedDate}</h3>
                  </div>
                  <span className="text-xs font-bold px-2.5 py-1 rounded-lg bg-nutrigas-lime/20 text-nutrigas-lime">
                    Cupo {selectedInfo.colaboradores.length}/{selectedInfo.cupoMax}
                  </span>
                </div>

                {selectedInfo.paro?.activo && (
                  <div className="rounded-lg bg-red-500/20 border border-red-400/50 p-3 text-xs text-red-100">
                    <strong>Día cancelado por paro:</strong> {selectedInfo.paro.motivo}
                  </div>
                )}

                {/* Lista de anotados */}
                <div className="space-y-2">
                  <p className="text-xs font-semibold text-white/80">Colaboradores anotados:</p>
                  {selectedInfo.colaboradores.length === 0 ? (
                    <p className="text-xs text-white/50">Aún no hay colaboradores anotados.</p>
                  ) : (
                    <ul className="space-y-2">
                      {selectedInfo.colaboradores.map((c) => (
                        <li
                          key={c.dni}
                          className="flex flex-col gap-1.5 rounded-lg bg-nutrigas-navy/70 border border-white/10 px-3 py-2 text-xs"
                        >
                          <div className="flex items-center justify-between">
                            <span>
                              {c.nombre} <span className="text-white/50">({c.dni})</span>
                            </span>
                            {isAdmin && (
                              <button
                                type="button"
                                onClick={() => handleAdminQuitar(c.dni)}
                                className="text-red-300 hover:underline cursor-pointer"
                              >
                                Quitar
                              </button>
                            )}
                          </div>
                          {isAdmin && (
                            <div className="flex items-center gap-1.5 pt-1">
                              <input
                                type="date"
                                value={moveTargetDate}
                                onChange={(e) => setMoveTargetDate(e.target.value)}
                                className="flex-1 rounded bg-white/10 border border-white/15 px-2 py-1 text-[11px] text-white"
                              />
                              <button
                                type="button"
                                onClick={() => handleAdminMover(c)}
                                className="px-2 py-1 rounded bg-nutrigas-sky/20 text-nutrigas-sky hover:bg-nutrigas-sky/30 text-[11px] cursor-pointer"
                              >
                                Mover
                              </button>
                            </div>
                          )}
                        </li>
                      ))}
                    </ul>
                  )}
                </div>

                {/* Acciones para Colaborador */}
                {!isAdmin && (
                  <div className="pt-2 space-y-2">
                    {isBookedByMe ? (
                      <button
                        type="button"
                        onClick={handleCancelarPropio}
                        className="w-full py-2.5 rounded-lg border border-red-400/60 bg-red-500/15 text-red-200 font-semibold text-sm hover:bg-red-500/25 transition cursor-pointer"
                      >
                        Darme de baja del turno
                      </button>
                    ) : (
                      <button
                        type="button"
                        disabled={
                          selectedInfo.paro?.activo ||
                          selectedInfo.colaboradores.length >= selectedInfo.cupoMax
                        }
                        onClick={handleReservarPropio}
                        className="w-full py-2.5 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold text-sm hover:brightness-105 transition disabled:opacity-40 cursor-pointer"
                      >
                        Pedir turno este día
                      </button>
                    )}
                    <p className="text-[11px] text-white/60">
                      Regla: cupo de 2 a 3 personas por día, máximo 1 turno por semana.
                    </p>
                  </div>
                )}

                {/* Acciones para Admin */}
                {isAdmin && (
                  <div className="pt-3 border-t border-white/10 space-y-4">
                    <div className="space-y-2">
                      <label className="block text-xs font-semibold text-nutrigas-sky">
                        Asignar colaborador al turno
                      </label>
                      <div className="flex gap-2">
                        <select
                          value={selectedColabDni}
                          onChange={(e) => setSelectedColabDni(e.target.value)}
                          className="flex-1 rounded-lg bg-nutrigas-navy border border-nutrigas-sky/30 px-2.5 py-2 text-xs text-white"
                        >
                          {COLABORADORES_DEMO.map((c) => (
                            <option key={c.dni} value={c.dni}>
                              {c.nombre} ({c.dni})
                            </option>
                          ))}
                        </select>
                        <button
                          type="button"
                          onClick={handleAdminAgregar}
                          className="px-3 py-2 rounded-lg bg-nutrigas-lime text-nutrigas-navy font-semibold text-xs hover:brightness-105 cursor-pointer"
                        >
                          Asignar
                        </button>
                      </div>
                    </div>

                    <div className="space-y-2 pt-2 border-t border-white/10">
                      <label className="block text-xs font-semibold text-nutrigas-yellow">
                        Bloqueo por paro / suspensión
                      </label>
                      {!selectedInfo.paro?.activo ? (
                        <>
                          <input
                            type="text"
                            value={paroMotivo}
                            onChange={(e) => setParoMotivo(e.target.value)}
                            placeholder="Motivo del paro (ej. Paro docente UNT)"
                            className="w-full rounded-lg bg-nutrigas-navy border border-nutrigas-sky/30 px-3 py-2 text-xs text-white placeholder:text-white/40"
                          />
                          <button
                            type="button"
                            onClick={() => handleToggleParo(true)}
                            className="w-full py-2 rounded-lg bg-red-500/20 border border-red-400/50 text-red-200 font-semibold text-xs hover:bg-red-500/30 cursor-pointer"
                          >
                            Marcar día como PARO
                          </button>
                        </>
                      ) : (
                        <button
                          type="button"
                          onClick={() => handleToggleParo(false)}
                          className="w-full py-2 rounded-lg bg-nutrigas-yellow text-nutrigas-navy font-semibold text-xs hover:brightness-105 cursor-pointer"
                        >
                          Levantar paro y rehabilitar día
                        </button>
                      )}
                    </div>
                  </div>
                )}
              </>
            )}
          </div>
        </div>
      </main>
    </div>
  );
}