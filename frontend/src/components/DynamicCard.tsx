import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faArrowUpRightFromSquare } from "@fortawesome/free-solid-svg-icons";
import styles from "./DynamicCard.module.css";
import type { ReactNode } from 'react';

interface DynamicCardProps {
    ariaLabel?: string;
    path: string;
    title: string;
    color?: string;
    children?: ReactNode;
}

export function DynamicCard({ariaLabel, path, title, color, children} : DynamicCardProps) {

    return (
        <div className={styles.container} aria-label={ariaLabel}
            style={{
                "--base-color": color,
            } as React.CSSProperties}
        >
            <h3>
                {/* Here, we must use a global (not scoped) class name
                    otherwise we cannot affect its behavior from outer components */}
                <a className="stretched_link" href={path} title={path}>
                    {title}
                    <FontAwesomeIcon className="mobileOnly" icon={faArrowUpRightFromSquare} />
                </a>
            </h3>
            {children}
        </div>
    );
}