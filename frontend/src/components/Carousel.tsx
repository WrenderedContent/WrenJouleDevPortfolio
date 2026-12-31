import { useEffect, useRef, type CSSProperties, type MouseEvent, type ReactNode } from 'react';
import styles from "./Carousel.module.css";

interface CarouselProps {
    children?: ReactNode[];
    fanRotation?: number;
}

function updateCardFan(carousel: HTMLElement | null) {
    if (!carousel) return;

    const cards = Array.from(carousel.children) as HTMLElement[];
    const carouselRect = carousel.getBoundingClientRect();
    const carouselCenter = carouselRect.left + carouselRect.width / 2;
    
    cards.forEach((card) => {
      const cardRect = card.getBoundingClientRect();
      const cardCenter = cardRect.left + cardRect.width / 2;
    
      // Normalized distance from center (-1 = left, 0 = dead center, 1 = right)
      const offset = (cardCenter - carouselCenter) / cardRect.width;
      const clampedOffset = Math.max(-1.5, Math.min(1.5, offset));
    
      const centered = Math.abs(offset) < 0.35;
      card.dataset.centered = String(centered);

      if (centered == true){
        card.style.setProperty('--scroll-offset', "0");
      } else {
        card.style.setProperty('--scroll-offset', clampedOffset.toFixed(3));
      }
    });
}

function handleCardClickCapture(e: MouseEvent<HTMLDivElement>) {
  // Only apply scroll-to-center behavior on mobile screens
  if (!window.matchMedia('(max-width: 768px)').matches) return;

  const carousel = e.currentTarget;
  const cards = Array.from(carousel.children) as HTMLElement[];
  const clickedCard = cards.find((card) => card.contains(e.target as Node));

  // If the user tapped a side card that isn't centered yet
  if (clickedCard && clickedCard.dataset.centered !== 'true') {
    e.preventDefault();
    e.stopPropagation();

    clickedCard.scrollIntoView({
      behavior: 'smooth',
      inline: 'center',
      block: 'nearest', // Prevents the whole page from jumping vertically
    });
  }
}

export function Carousel({fanRotation, children} : CarouselProps) {
    const carouselRef = useRef<HTMLDivElement>(null);

    useEffect(() => {
        const handleUpdate = () => updateCardFan(carouselRef.current);
        handleUpdate();
        window.addEventListener('resize', handleUpdate);

        return () => window.removeEventListener('resize', handleUpdate);
    }, [children])

    return (
        <div ref={carouselRef}
            onScroll={(e) => updateCardFan(e.currentTarget)}
            onClickCapture={handleCardClickCapture}
            className={styles.carousel}
            style={{
                "--rotate-angle": fanRotation
            } as CSSProperties}
        >
        {children?.map((child, index) => {
            const center = (children.length - 1) / 2;
            const offset = index - center;

            return (
                <div key={index} className={styles['carousel-item']} style={{
                    "--offset-index": offset
                } as CSSProperties}>
                    <div className={styles['carousel-dot-left']}>⬤</div>
                    {child}
                    <div className={styles['carousel-dot-right']}>⬤</div>
                </div>
            );
        })}
        </div>
    );
}