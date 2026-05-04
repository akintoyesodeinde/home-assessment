/**
 * Render a single product card.
 * @param {{ product: any }} props
 */
export default function ProductCard({ product }) {
  const colourMap = {
    red: '#ef5350',
    blue: '#42a5f5',
    green: '#66bb6a',
    yellow: '#ffee58',
    black: '#424242',
    white: '#fafafa',
    orange: '#ffa726',
    purple: '#ab47bc',
    pink: '#ec407a',
    grey: '#9e9e9e',
    gray: '#9e9e9e',
    brown: '#8d6e63',
    silver: '#bdbdbd',
    gold: '#ffd54f',
  };

  const swatchColor = colourMap[product.colour?.toLowerCase()] || '#7c4dff';

  const formatDate = (iso) => {
    if (!iso) return '';
    return new Date(iso).toLocaleDateString('en-GB', {
      day: '2-digit',
      month: 'short',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  const formatPrice = (price) => {
    return new Intl.NumberFormat('en-GB', {
      style: 'currency',
      currency: 'GBP',
    }).format(price);
  };

  return (
    <div className="product-card">
      <div className="product-card-header">
        <h3 className="product-name">{product.name}</h3>
        <span className="product-sku">{product.sku}</span>
      </div>

      {product.description && (
        <p className="product-description">{product.description}</p>
      )}

      <div className="product-footer">
        <span className="product-price">{formatPrice(product.price)}</span>
        <span className="product-colour">
          <span className="colour-swatch" style={{ backgroundColor: swatchColor }}></span>
          {product.colour}
        </span>
      </div>

      <div className="product-date">
        {formatDate(product.createdAt)}
      </div>
    </div>
  );
}
