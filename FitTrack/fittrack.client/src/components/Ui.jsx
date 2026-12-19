export function PageHeading({ eyebrow, title, description, action }) {
  return (
    <div className="page-heading">
      <div>
        {eyebrow && <p className="eyebrow">{eyebrow}</p>}
        <h1>{title}</h1>
        {description && <p className="page-description">{description}</p>}
      </div>
      {action && <div className="heading-action">{action}</div>}
    </div>
  );
}

export function Alert({ children, tone = 'error', onDismiss }) {
  if (!children) return null;
  return (
    <div className={`alert alert-${tone}`} role={tone === 'error' ? 'alert' : 'status'}>
      <span>{children}</span>
      {onDismiss && <button className="alert-close" type="button" onClick={onDismiss} aria-label="Fechar aviso">×</button>}
    </div>
  );
}

export function Loading({ label = 'A carregar...' }) {
  return <div className="loading-state"><span className="spinner" />{label}</div>;
}

export function EmptyState({ title, children }) {
  return (
    <div className="empty-state">
      <span className="empty-icon" aria-hidden="true">○</span>
      <h3>{title}</h3>
      {children && <p>{children}</p>}
    </div>
  );
}
