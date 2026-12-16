import { apiRequest } from './api';

const USE_MOCK = import.meta.env.VITE_USE_MOCK_AUTH === 'true';
const STORAGE_KEY = 'nutrigas_turnos_mock_v1';

// Feriados fijos de ejemplo (formato YYYY-MM-DD)
export const FERIADOS_OFICIALES = {
  '2026-12-08': 'Inmaculada Concepción de María',
  '2026-12-25': 'Navidad',
  '2027-01-01': 'Año Nuevo',
  '2027-03-24': 'Día Nacional de la Memoria',
  '2027-04-02': 'Día del Veterano y de los Caídos en Malvinas',
};

export const COLABORADORES_DEMO = [
  { dni: '40123456', nombre: 'Colaborador Demo' },
  { dni: '41222333', nombre: 'Lucía Fernández' },
  { dni: '42333444', nombre: 'Martín Gómez' },
  { dni: '43444555', nombre: 'Sofía Rojas' },
  { dni: '44555666', nombre: 'Tomás Herrera' },
];

function getInitialMockData() {
  return {
    // Estructura: { 'YYYY-MM-DD': { cupoMax: 3, colaboradores: [{ dni, nombre }], paro: { activo: boolean, motivo: string } } }
    dias: {
      '2026-12-17': {
        cupoMax: 3,
        colaboradores: [
          { dni: '41222333', nombre: 'Lucía Fernández' },
          { dni: '42333444', nombre: 'Martín Gómez' },
        ],
        paro: null,
      },
      '2026-12-18': {
        cupoMax: 3,
        colaboradores: [{ dni: '43444555', nombre: 'Sofía Rojas' }],
        paro: {
          activo: true,
          motivo: 'Paro docente universitario — Quinta Agronómica cerrada',
        },
      },
    },
  };
}

function readMockStore() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? JSON.parse(raw) : getInitialMockData();
  } catch {
    return getInitialMockData();
  }
}

function writeMockStore(data) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(data));
}

// Devuelve el lunes de la semana de una fecha YYYY-MM-DD para validar "máximo 1 turno por semana"
function getWeekKey(dateStr) {
  const [y, m, d] = dateStr.split('-').map(Number);
  const date = new Date(y, m - 1, d);
  const day = date.getDay(); // 0 dom .. 6 sab
  const diff = date.getDate() - day + (day === 0 ? -6 : 1);
  const monday = new Date(y, m - 1, diff);
  return `${monday.getFullYear()}-${String(monday.getMonth() + 1).padStart(2, '0')}-${String(
    monday.getDate()
  ).padStart(2, '0')}`;
}

export async function getTurnosMes(year, month, token) {
  if (USE_MOCK) {
    return readMockStore().dias;
  }
  return apiRequest(`/turnos?year=${year}&month=${month}`, { token });
}

export async function reservarTurno(fecha, colaborador, token) {
  if (USE_MOCK) {
    const store = readMockStore();
    const dia = store.dias[fecha] || { cupoMax: 3, colaboradores: [], paro: null };

    if (dia.paro?.activo) {
      throw new Error('No se puede reservar: el día está cancelado por paro.');
    }
    if (dia.colaboradores.some((c) => c.dni === colaborador.dni)) {
      throw new Error('Ya estás anotado en este turno.');
    }
    if (dia.colaboradores.length >= dia.cupoMax) {
      throw new Error('El cupo para este día ya está completo (3/3).');
    }

    // Validar máximo 1 turno por semana
    const targetWeek = getWeekKey(fecha);
    for (const [otraFecha, info] of Object.entries(store.dias)) {
      if (
        otraFecha !== fecha &&
        getWeekKey(otraFecha) === targetWeek &&
        !info.paro?.activo &&
        info.colaboradores.some((c) => c.dni === colaborador.dni)
      ) {
        throw new Error(`Ya tenés un turno reservado esta semana (${otraFecha}).`);
      }
    }

    dia.colaboradores.push({ dni: colaborador.dni, nombre: colaborador.nombre });
    store.dias[fecha] = dia;
    writeMockStore(store);
    return store.dias;
  }

  return apiRequest('/turnos/reservar', {
    method: 'POST',
    token,
    body: JSON.stringify({ fecha }),
  });
}

export async function cancelarTurno(fecha, dni, token) {
  if (USE_MOCK) {
    const store = readMockStore();
    const dia = store.dias[fecha];
    if (!dia) return store.dias;

    dia.colaboradores = dia.colaboradores.filter((c) => c.dni !== dni);
    store.dias[fecha] = dia;
    writeMockStore(store);
    return store.dias;
  }

  return apiRequest('/turnos/cancelar', {
    method: 'DELETE',
    token,
    body: JSON.stringify({ fecha, dni }),
  });
}

export async function toggleParoDia(fecha, activo, motivo, token) {
  if (USE_MOCK) {
    const store = readMockStore();
    const dia = store.dias[fecha] || { cupoMax: 3, colaboradores: [], paro: null };
    dia.paro = activo ? { activo: true, motivo: motivo.trim() || 'Paro / Suspensión de actividades' } : null;
    store.dias[fecha] = dia;
    writeMockStore(store);
    return store.dias;
  }

  return apiRequest('/turnos/paro', {
    method: 'PUT',
    token,
    body: JSON.stringify({ fecha, activo, motivo }),
  });
}

export async function moverColaboradorTurno(fechaOrigen, fechaDestino, colaborador, token) {
  if (USE_MOCK) {
    await cancelarTurno(fechaOrigen, colaborador.dni, token);
    return reservarTurno(fechaDestino, colaborador, token);
  }

  return apiRequest('/turnos/mover', {
    method: 'PUT',
    token,
    body: JSON.stringify({ fechaOrigen, fechaDestino, dni: colaborador.dni }),
  });
}