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

export async function getPlanillas(token) {
  if (USE_MOCK) {
    return readMockPlanillas();
  }
  return apiRequest('/planillas', { token });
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

  return apiRequest('/planillas', {
    method: 'POST',
    token,
    body: JSON.stringify(payload),
  });
}