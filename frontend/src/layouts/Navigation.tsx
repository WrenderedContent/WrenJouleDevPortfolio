import { useState } from "react";
import { NavLink, type Navigation } from 'react-router-dom'

interface NavItem {
    label: string;
    path?: string;
    subItems?: NavItem[];
}

const navItems: NavItem[] = [
    { label: "Home", path: "/" },
    {
        label: "Demos",
        subItems: [
            { label: "API Integration", path: "/demo/integration" },
            { label: "Data Dashboard", path: "/demo/dashboard" },
            { label: "Form Modernization", path: "/demo/modernize" }
        ]
    },
    { label: "About", path: "/about" }
]


export function Navigation() {

    const [openMenu, setOpenMenu] = useState<string | null>(null);
    function OpenMenu(item : NavItem){
        if (!item.subItems) return;
        setOpenMenu(item.label);
    }
    function CloseMenu(){
        setOpenMenu(null);
    }

    function tsxLinkNav(item: NavItem){
        return (item.path &&
            <NavLink to={item.path} className="nav-link">
                {item.label}
            </NavLink>
        );
    }

    function tsxButtonNav(item: NavItem){
        return (
            <>
                <button type="button" className="nav-button" aria-expanded={openMenu === item.label} onClick={() => setOpenMenu(openMenu === item.label ? null : item.label)}>
                    {item.label}
                    <span className="navIconDown">▼</span>
                </button>
                {tsxSubmenu(item)}
            </>
        );
    }

    function tsxSubmenu(item: NavItem){
        if (openMenu != item.label || !item.subItems) return;
        return (
            <ul className="submenu">
                {item.subItems.map((sub) => (sub.path &&
                    <li key={sub.path}>
                        <NavLink to={sub.path} className="submenu-link" onClick={CloseMenu}>
                             {sub.label}
                        </NavLink>
                    </li>
                ))}
            </ul>
        );
    }

    return (
        <nav className="main-navigation">
            <ul className="nav-list">
                {/* For each item in the navItems list, make a NavLink if it has no items; otherwise make a button that opens a sub menu */}
                {navItems.map((item) => (
                    <li key={item.label} className="nav-item" onMouseEnter={() => OpenMenu(item)} onMouseLeave={CloseMenu}>
                        {item.subItems ? tsxButtonNav(item) : tsxLinkNav(item)}
                    </li>
                ))}
            </ul>
        </nav>
    );
}