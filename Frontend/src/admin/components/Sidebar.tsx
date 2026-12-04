type SidebarProps = {
  activePage: string;
  onNavigate: (page: string) => void;
  collapsed: boolean;
  onToggle: () => void;
};

const navigation = [
  {
    heading: 'MAIN MENU',
    items: [{ name: 'Overview', icon: '◈' }],
  },
  {
    heading: 'HOSPITAL OPERATIONS',
    items: [
      { name: 'Wards & Beds', icon: '▦' },
      { name: 'Rooms', icon: '▣' },
      { name: 'Ambulances', icon: '✚' },
      { name: 'Locations & Roads', icon: '⌖' },
    ],
  },
  {
    heading: 'SECURITY & INSIGHTS',
    items: [
      { name: 'IDS Monitoring', icon: '⬡' },
      { name: 'Alerts', icon: '♧' },
      { name: 'Analytics', icon: '▥' },
    ],
  },
];

function Sidebar({
  activePage,
  onNavigate,
  collapsed,
  onToggle,
}: SidebarProps) {
  return (
    <aside className={`admin-sidebar ${collapsed ? 'collapsed' : ''}`}>
      <div className="brand">
        <div className="brand-icon">✚</div>

        {!collapsed && (
          <div className="brand-text">
            <h2>HMERS</h2>
            <span>Hospital Intelligence</span>
          </div>
        )}

        <button
          className="sidebar-toggle"
          onClick={onToggle}
          title={collapsed ? 'Expand sidebar' : 'Collapse sidebar'}
          aria-label={collapsed ? 'Expand sidebar' : 'Collapse sidebar'}
        >
          {collapsed ? '›' : '☰'}
        </button>
      </div>

      {!collapsed && <div className="sidebar-label">WORKSPACE</div>}

      <nav className="sidebar-nav">
        {navigation.map((group) => (
          <div className="nav-group" key={group.heading}>
            {!collapsed && <p className="nav-heading">{group.heading}</p>}

            {group.items.map((item) => (
              <button
                key={item.name}
                className={`nav-item ${
                  activePage === item.name ? 'active' : ''
                }`}
                onClick={() => onNavigate(item.name)}
                title={collapsed ? item.name : ''}
              >
                <span className="nav-icon">{item.icon}</span>

                {!collapsed && <span>{item.name}</span>}

                {!collapsed && activePage === item.name && (
                  <span className="nav-indicator" />
                )}
              </button>
            ))}
          </div>
        ))}
      </nav>

      {!collapsed && (
        <div className="sidebar-bottom">
          <div className="system-status">
            <span className="status-dot" />
            <div>
              <strong>System Workspace</strong>
              <small>HMERS Administration</small>
            </div>
          </div>
          <span className="sidebar-version">HMERS · Admin Portal</span>
        </div>
      )}
    </aside>
  );
}

export default Sidebar;