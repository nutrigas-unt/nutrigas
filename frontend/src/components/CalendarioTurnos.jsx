import { FERIADOS_OFICIALES } from '../services/turnosService';

const DIAS_SEMANA = ['Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb', 'Dom'];
const MESES = [
  'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
  'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre',
];

function formatDateKey(year, month, day) {
  return `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
}

export default function CalendarioTurnos({
  year,
  month,
  onChangeMonth,
  diasData,
  selectedDate,
  onSelectDate,
  currentUserDni,
}) {
  const firstDayOfMonth = new Date(year, month, 1);
  const daysInMonth = new Date(year, month + 1, 0).getDate();

  // Convertir getDay() (0=Dom..6=Sab) a índice donde 0=Lun..6=Dom
  const startOffset = (firstDayOfMonth.getDay() + 6) % 7;

  const cells = [];
  for (let i = 0; i < startOffset; i++) {
    cells.push(null);
  }
  for (let d = 1; d <= daysInMonth; d++) {
    cells.push(d);
  }

  return (
    <div className="rounded-2xl border border-nutrigas-sky/25 bg-white/5 p-4 sm:p-6 space-y-4">
      {/* Encabezado del mes */}
      <div className="flex items-center justify-between gap-2">
        <button
          type="button"
          onClick={() => onChangeMonth(-1)}
          className="px-3 py-1.5 rounded-lg border border-nutrigas-sky/30 text-xs sm:text-sm text-nutrigas-sky hover:bg-nutrigas-sky/10 transition cursor-pointer"
        >
          ← Anterior
        </button>

        <h2 className="font-display text-lg sm:text-xl font-bold text-white">
          {MESES[month]} {year}
        </h2>

        <button
          type="button"
          onClick={() => onChangeMonth(1)}
          className="px-3 py-1.5 rounded-lg border border-nutrigas-sky/30 text-xs sm:text-sm text-nutrigas-sky hover:bg-nutrigas-sky/10 transition cursor-pointer"
        >
          Siguiente →
        </button>
      </div>

      {/* Leyenda rápida */}
      <div className="flex flex-wrap gap-3 text-[11px] sm:text-xs text-white/75">
        <span className="flex items-center gap-1.5">
          <span className="w-2.5 h-2.5 rounded-full bg-nutrigas-lime inline-block" /> Cupo disponible
        </span>
        <span className="flex items-center gap-1.5">
          <span className="w-2.5 h-2.5 rounded-full bg-nutrigas-sky inline-block" /> Tu turno
        </span>
        <span className="flex items-center gap-1.5">
          <span className="w-2.5 h-2.5 rounded-full bg-red-400 inline-block" /> Paro / Cancelado
        </span>
        <span className="flex items-center gap-1.5">
          <span className="w-2.5 h-2.5 rounded-full bg-nutrigas-yellow inline-block" /> Feriado
        </span>
      </div>

      {/* Nombres de los días */}
      <div className="grid grid-cols-7 gap-1.5 sm:gap-2 text-center text-xs font-semibold text-nutrigas-sky">
        {DIAS_SEMANA.map((dia) => (
          <div key={dia} className="py-1">
            {dia}
          </div>
        ))}
      </div>

      {/* Grilla de días */}
      <div className="grid grid-cols-7 gap-1.5 sm:gap-2">
        {cells.map((day, idx) => {
          if (!day) {
            return <div key={`empty-${idx}`} className="h-16 sm:h-20 rounded-lg bg-white/[0.02]" />;
          }

          const dateObj = new Date(year, month, day);
          const dayOfWeek = dateObj.getDay(); // 0=Dom, 6=Sab
          const isWeekend = dayOfWeek === 0 || dayOfWeek === 6;
          const dateKey = formatDateKey(year, month, day);
          const feriado = FERIADOS_OFICIALES[dateKey];
          const info = diasData[dateKey] || { cupoMax: 3, colaboradores: [], paro: null };

          const count = info.colaboradores.length;
          const isParo = Boolean(info.paro?.activo);
          const isFull = count >= info.cupoMax;
          const isMine = currentUserDni
            ? info.colaboradores.some((c) => c.dni === currentUserDni)
            : false;
          const isSelected = selectedDate === dateKey;
          const isBlocked = isWeekend || Boolean(feriado);

          let cellStyle =
            'border-nutrigas-sky/20 bg-nutrigas-navy/70 hover:border-nutrigas-lime/70 cursor-pointer';
          if (isBlocked) {
            cellStyle = 'border-white/10 bg-white/[0.03] opacity-50 cursor-not-allowed';
          } else if (isParo) {
            cellStyle = 'border-red-400/60 bg-red-500/15 hover:border-red-400 cursor-pointer';
          } else if (isMine) {
            cellStyle = 'border-nutrigas-sky bg-nutrigas-sky/20 cursor-pointer';
          } else if (isFull) {
            cellStyle = 'border-white/25 bg-white/10 cursor-pointer';
          }

          return (
            <button
              key={dateKey}
              type="button"
              disabled={isBlocked}
              onClick={() => !isBlocked && onSelectDate(dateKey)}
              className={`h-16 sm:h-20 rounded-xl border p-1.5 sm:p-2 flex flex-col justify-between text-left transition ${cellStyle} ${
                isSelected ? 'ring-2 ring-nutrigas-lime' : ''
              }`}
            >
              <div className="flex items-center justify-between w-full">
                <span className="text-xs sm:text-sm font-bold text-white">{day}</span>
                {isMine && !isParo && (
                  <span className="w-2 h-2 rounded-full bg-nutrigas-sky" title="Tu turno" />
                )}
              </div>

              <div className="text-[10px] sm:text-xs leading-tight">
                {isWeekend && <span className="text-white/40">Cerrado</span>}
                {!isWeekend && feriado && (
                  <span className="text-nutrigas-yellow font-medium line-clamp-1">Feriado</span>
                )}
                {!isBlocked && isParo && (
                  <span className="text-red-300 font-semibold">PARO</span>
                )}
                {!isBlocked && !isParo && (
                  <span
                    className={`font-semibold ${
                      isFull ? 'text-white/70' : 'text-nutrigas-lime'
                    }`}
                  >
                    {count}/{info.cupoMax}
                  </span>
                )}
              </div>
            </button>
          );
        })}
      </div>
    </div>
  );
}