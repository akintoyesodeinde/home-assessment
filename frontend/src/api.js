const API_BASE = 'http://localhost:5279/api';

/** @type {string | null} */
let authToken = null;

/**
 * Set the JWT auth token for all subsequent requests.
 * @param {string | null} token
 */
export function setToken(token) {
  authToken = token;
  if (token) {
    localStorage.setItem('products_api_token', token);
  } else {
    localStorage.removeItem('products_api_token');
  }
}

/**
 * Get the stored token (from memory or localStorage).
 * @returns {string | null}
 */
export function getToken() {
  if (!authToken) {
    authToken = localStorage.getItem('products_api_token');
  }
  return authToken;
}

/**
 * Check if user is currently authenticated.
 * @returns {boolean}
 */
export function isAuthenticated() {
  return !!getToken();
}

/**
 * Clear auth state and remove stored token.
 */
export function logout() {
  authToken = null;
  localStorage.removeItem('products_api_token');
}

/**
 * Make an API request with optional auth headers.
 * @param {string} path
 * @param {RequestInit} options
 * @returns {Promise<any>}
 */
async function apiRequest(path, options = {}) {
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers,
  };

  const token = getToken();
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }

  const response = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers,
  });

  // Handle 401 — token expired or invalid
  if (response.status === 401) {
    logout();
    throw new ApiError('Authentication required. Please log in again.', 401);
  }

  const data = await response.json();

  if (!response.ok) {
    const message = data.errors?.join(', ') || data.message || 'An unexpected error occurred';
    throw new ApiError(message, response.status, data.errors);
  }

  return data;
}

/**
 * Custom error class for API errors.
 */
export class ApiError extends Error {
  constructor(message, status, errors = []) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.errors = errors;
  }
}

// ─── Auth ───

/**
 * Login with credentials and store the JWT token.
 * @param {string} username
 * @param {string} password
 * @returns {Promise<{token: string, expiresAt: string}>}
 */
export async function login(username, password) {
  const result = await apiRequest('/auth/token', {
    method: 'POST',
    body: JSON.stringify({ username, password }),
  });
  setToken(result.data.token);
  return result.data;
}

// ─── Health ───

/**
 * Check API health status (no auth needed).
 * @returns {Promise<any>}
 */
export async function checkHealth() {
  const response = await fetch(`${API_BASE}/health`);
  return response.json();
}

// ─── Products ───

/**
 * Create a new product.
 * @param {{ name: string, description?: string, colour: string, price: number, sku: string }} product
 * @returns {Promise<any>}
 */
export async function createProduct(product) {
  return apiRequest('/v1/products', {
    method: 'POST',
    body: JSON.stringify(product),
  });
}

/**
 * Get all products, optionally filtered by colour.
 * @param {string} [colour]
 * @returns {Promise<any>}
 */
export async function getProducts(colour) {
  const query = colour ? `?colour=${encodeURIComponent(colour)}` : '';
  return apiRequest(`/v1/products${query}`);
}
