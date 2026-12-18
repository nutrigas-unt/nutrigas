import { apiRequest } from './api';

const USE_MOCK = import.meta.env.VITE_USE_MOCK_AUTH === 'true';
const STORAGE_KEY = 'nutrigas_planillas_mock_v1';

function readMockPlanillas() {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? JSON.parse(raw) : [];
  } catch {
    return [];
  }
}

function writeMockPlanillas(list) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(list));
}

// Adapta PlanillaResponseDto del backend al formato que usa la UI
// (fecha, cargadoPor, asistencia[]) para que el historial se vea igual que en modo mock.
function mapPlanillaFromApi(item) {
  const nombre = item.colaboradorNombre || 'Colaborador';
  const asistente = item.colaboradorDni ? `${nombre} (${item.colaboradorDni})` : nombre;
  return {
    id: item.id,
    fecha: item.fechaTurno,
    cargadoPor: nombre,
    kilosResiduos: item.kilosResiduos,
    litrosBiol: item.litrosBiol,
    ph: item.ph,
    temperatura: item.temperatura,
    asistencia: item.asistio ? [asistente] : [],
    observaciones: item.observaciones || '',
    creadoEn: item.fechaCarga,
  };
}

// Arma el cuerpo esperado por CreatePlanillaRequestDto (POST /api/planillas).
function mapPlanillaToApi(payload) {
  return {
    fecha: payload.fecha,
    kilosResiduos: payload.kilosResiduos,
    litrosBiol: payload.litrosBiol,
    ph: payload.ph,
    temperatura: payload.temperatura,
    asistio: true,
    observaciones: payload.observaciones || null,
    ...(payload.colaboradorId ? { colaboradorId: payload.colaboradorId } : {}),
  };
}

export async function getPlanillas(token) {
  if (USE_MOCK) {
    return readMockPlanillas();
  }
  const data = await apiRequest('/planillas', { token });
  return Array.isArray(data) ? data.map(mapPlanillaFromApi) : [];
}

export async function crearPlanilla(payload, token) {
  if (USE_MOCK) {
    const list = readMockPlanillas();
    const nueva = {
      id: Date.now(),
      creadoEn: new Date().toISOString(),
      ...payload,
    };
    const updated = [nueva, ...list];
    writeMockPlanillas(updated);
    return updated;
  }

  await apiRequest('/planillas', {
    method: 'POST',
    token,
    body: JSON.stringify(mapPlanillaToApi(payload)),
  });

  // El backend devuelve solo la planilla creada: recargamos el historial completo.
  return getPlanillas(token);
}