type TopbarProps = {
  activePage: string;
};

function Topbar({ activePage }: TopbarProps) {
  return (
    <header className="admin-topbar">
      <div className="breadcrumb">
        <span>HMERS</span>
        <span className="breadcrumb-separator">/</span>
        <strong>{activePage}</strong>
      </div>

      <div className="topbar-right">
        <div className="live-indicator">
          <span className="status-dot" />
          System Online
        </div>

        <button className="notification-button" aria-label="Notifications">
          ♧
          <span className="notification-dot" />
        </button>

        <div className="profile">
          <div className="profile-avatar">A</div>
          <div className="profile-info">
            <strong>Administrator</strong>
            <small>System Admin</small>
          </div>
        </div>
      </div>
    </header>
  );
}

export default Topbar;