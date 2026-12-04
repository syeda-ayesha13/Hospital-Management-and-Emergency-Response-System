type StatCardProps = {
  title: string;
  value: string;
  subtitle: string;
  icon: string;
  accent: string;
};

function StatCard({
  title,
  value,
  subtitle,
  icon,
  accent,
}: StatCardProps) {
  return (
    <div className={`stat-card ${accent}`}>
      <div className="stat-card-top">
        <span className="stat-title">{title}</span>
        <span className="stat-icon">{icon}</span>
      </div>

      <div className="stat-value">{value}</div>
      <div className="stat-subtitle">{subtitle}</div>

      <div className="stat-glow" />
    </div>
  );
}

export default StatCard;