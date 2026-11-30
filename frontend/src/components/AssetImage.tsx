import type { ReactNode } from 'react';
import styles from "./AssetImage.module.css";

interface PlaceholderImageProps {
    src: string;
    alt: string;
    caption?: string;
    children?: ReactNode;
}

export function AssetImage({ src, alt, caption, children }: PlaceholderImageProps) {
  return (
      <div className={styles.container}>
          <img src={src} alt={alt} />

          { /* Only renders the plain text caption if a string is actually passed in */}
          {caption && (
              <p className={styles.caption} >
                  {caption}
              </p>
          )}

          { /* Only renders the wrapper if children are actually passed in */ }
          {children && (
              <div className={styles.caption}>
                  {children}
              </div>
          )}

      </div>
  );
}