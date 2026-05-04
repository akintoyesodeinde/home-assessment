import { useState, useEffect, useCallback } from 'react';
import { getProducts } from '../api';
import ProductCard from './ProductCard';
import CreateProductModal from './CreateProductModal';

const COLOUR_OPTIONS = [
  '', 'Red', 'Blue', 'Green', 'Yellow', 'Black', 'White',
  'Orange', 'Purple', 'Pink', 'Grey', 'Brown', 'Silver', 'Gold'
];

/**
 * Product list page with colour filter and create modal.
 */
export default function ProductList() {
  const [products, setProducts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [colourFilter, setColourFilter] = useState('');
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [successMessage, setSuccessMessage] = useState('');

  const fetchProducts = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const result = await getProducts(colourFilter || undefined);
      setProducts(result.data || []);
    } catch (err) {
      setError(err.message || 'Failed to load products');
    } finally {
      setLoading(false);
    }
  }, [colourFilter]);

  useEffect(() => {
    fetchProducts();
  }, [fetchProducts]);

  // Auto-dismiss success messages
  useEffect(() => {
    if (successMessage) {
      const timer = setTimeout(() => setSuccessMessage(''), 4000);
      return () => clearTimeout(timer);
    }
  }, [successMessage]);

  const handleProductCreated = (product) => {
    setShowCreateModal(false);
    setSuccessMessage(`"${product.name}" created successfully!`);
    fetchProducts();
  };

  return (
    <>
      {successMessage && (
        <div className="alert alert-success">
          <span>✓</span> {successMessage}
        </div>
      )}

      {error && (
        <div className="alert alert-error">
          <span>⚠</span> {error}
          <button
            className="btn btn-secondary btn-sm"
            onClick={fetchProducts}
            style={{ marginLeft: 'auto' }}
          >
            Retry
          </button>
        </div>
      )}

      <div className="products-toolbar">
        <div className="products-toolbar-left">
          <div className="filter-input-group">
            <span className="filter-icon">🎨</span>
            <select
              id="colour-filter"
              className="form-select filter-input"
              value={colourFilter}
              onChange={(e) => setColourFilter(e.target.value)}
            >
              <option value="">All Colours</option>
              {COLOUR_OPTIONS.filter(Boolean).map((c) => (
                <option key={c} value={c}>{c}</option>
              ))}
            </select>
          </div>
          <span className="products-count">
            {loading ? 'Loading...' : `${products.length} product${products.length !== 1 ? 's' : ''}`}
          </span>
        </div>

        <button
          className="btn btn-primary"
          onClick={() => setShowCreateModal(true)}
        >
          + New Product
        </button>
      </div>

      {loading ? (
        <div className="loading-container">
          <div className="spinner"></div>
          <span className="loading-text">Loading products...</span>
        </div>
      ) : products.length === 0 ? (
        <div className="empty-state">
          <div className="empty-icon">📦</div>
          <h3 className="empty-title">
            {colourFilter ? `No ${colourFilter} products found` : 'No products yet'}
          </h3>
          <p className="empty-text">
            {colourFilter
              ? 'Try a different colour filter or create a new product.'
              : 'Create your first product to get started.'
            }
          </p>
          {!colourFilter && (
            <button
              className="btn btn-primary"
              onClick={() => setShowCreateModal(true)}
              style={{ marginTop: '1rem' }}
            >
              + Create First Product
            </button>
          )}
        </div>
      ) : (
        <div className="product-grid">
          {products.map((product) => (
            <ProductCard key={product.id} product={product} />
          ))}
        </div>
      )}

      {showCreateModal && (
        <CreateProductModal
          onClose={() => setShowCreateModal(false)}
          onCreated={handleProductCreated}
        />
      )}
    </>
  );
}
