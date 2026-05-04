import { useState } from 'react';
import { createProduct } from '../api';

const COLOUR_OPTIONS = [
  'Red', 'Blue', 'Green', 'Yellow', 'Black', 'White',
  'Orange', 'Purple', 'Pink', 'Grey', 'Brown', 'Silver', 'Gold'
];

const initialForm = {
  name: '',
  description: '',
  colour: '',
  price: '',
  sku: '',
};

/**
 * Modal form for creating a new product.
 * @param {{ onClose: () => void, onCreated: (product: any) => void }} props
 */
export default function CreateProductModal({ onClose, onCreated }) {
  const [form, setForm] = useState(initialForm);
  const [loading, setLoading] = useState(false);
  const [errors, setErrors] = useState([]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErrors([]);
    setLoading(true);

    try {
      const payload = {
        ...form,
        price: parseFloat(form.price) || 0,
      };
      const result = await createProduct(payload);
      onCreated(result.data);
    } catch (err) {
      if (err.errors && err.errors.length > 0) {
        setErrors(err.errors);
      } else {
        setErrors([err.message || 'Failed to create product']);
      }
    } finally {
      setLoading(false);
    }
  };

  // Close on overlay click
  const handleOverlayClick = (e) => {
    if (e.target === e.currentTarget) onClose();
  };

  return (
    <div className="modal-overlay" onClick={handleOverlayClick}>
      <div className="modal" role="dialog" aria-modal="true" aria-labelledby="create-product-title">
        <div className="modal-header">
          <h2 className="modal-title" id="create-product-title">Create New Product</h2>
          <button className="modal-close" onClick={onClose} aria-label="Close">&times;</button>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="modal-body">
            {errors.length > 0 && (
              <div className="alert alert-error">
                <div>
                  {errors.map((err, i) => (
                    <div key={i}>• {err}</div>
                  ))}
                </div>
              </div>
            )}

            <div className="form-group">
              <label className="form-label" htmlFor="product-name">Name *</label>
              <input
                id="product-name"
                className="form-input"
                name="name"
                placeholder="e.g. Premium Widget"
                value={form.name}
                onChange={handleChange}
                required
                maxLength={200}
                autoFocus
              />
            </div>

            <div className="form-group">
              <label className="form-label" htmlFor="product-description">Description</label>
              <textarea
                id="product-description"
                className="form-textarea"
                name="description"
                placeholder="Optional product description..."
                value={form.description}
                onChange={handleChange}
                maxLength={2000}
              />
            </div>

            <div className="form-row">
              <div className="form-group">
                <label className="form-label" htmlFor="product-colour">Colour *</label>
                <select
                  id="product-colour"
                  className="form-select"
                  name="colour"
                  value={form.colour}
                  onChange={handleChange}
                  required
                >
                  <option value="">Select colour</option>
                  {COLOUR_OPTIONS.map((c) => (
                    <option key={c} value={c}>{c}</option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label className="form-label" htmlFor="product-price">Price (£) *</label>
                <input
                  id="product-price"
                  className="form-input"
                  name="price"
                  type="number"
                  step="0.01"
                  min="0.01"
                  placeholder="29.99"
                  value={form.price}
                  onChange={handleChange}
                  required
                />
              </div>
            </div>

            <div className="form-group">
              <label className="form-label" htmlFor="product-sku">SKU *</label>
              <input
                id="product-sku"
                className="form-input"
                name="sku"
                placeholder="e.g. PRD-001"
                value={form.sku}
                onChange={handleChange}
                required
                maxLength={50}
              />
              <div className="form-error" style={{ color: 'var(--text-muted)', fontSize: '0.75rem' }}>
                Alphanumeric and hyphens only (e.g. ABC-123)
              </div>
            </div>
          </div>

          <div className="modal-footer">
            <button type="button" className="btn btn-secondary" onClick={onClose} disabled={loading}>
              Cancel
            </button>
            <button type="submit" className="btn btn-primary" disabled={loading}>
              {loading ? (
                <>
                  <span className="spinner" style={{ width: 14, height: 14, borderWidth: 2 }}></span>
                  Creating...
                </>
              ) : (
                '✨ Create Product'
              )}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
