import styles from "./DynamicCard.module.css";
import type { ReactNode } from 'react';

interface DynamicCardProps {
    ariaLabel?: string;
    path: string;
    title: string;
    color?: string;
    children?: ReactNode;
    rotationOffset?: number;
}

export function DynamicCard({ariaLabel, path, title, color, rotationOffset, children} : DynamicCardProps) {

    return (
        <div className={styles.container} aria-label={ariaLabel}
            style={{
                "--rotate-angle": rotationOffset,
                "--base-color": color,
            } as React.CSSProperties}
        >
            <h3><a className={styles.stretched_link} href={path} title={path}>{title}</a></h3>
            {children}
        </div>
    );
}