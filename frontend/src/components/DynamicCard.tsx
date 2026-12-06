import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import styles from "./DynamicCard.module.css";
import type { ReactNode } from 'react';
import { faArrowUpRightFromSquare } from "@fortawesome/free-solid-svg-icons";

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
                <a className={styles.stretched_link} href={path} title={path}>
                    {title}
                    <FontAwesomeIcon className="mobileOnly" icon={faArrowUpRightFromSquare} />
                </a>
            </h3>
            {children}
        </div>
    );
}