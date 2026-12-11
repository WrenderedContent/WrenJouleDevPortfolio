import { AssetImage } from '../components/AssetImage';

export function Demo_FormModernization() {

    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    return (
        <div>
            <AssetImage src={constructionImagePath} alt="Under Construction">
                <p>Great stuff coming soon! This site will showcase my development experience and capabilities through an interactive,
                    mobile and desktop browser friendly web app.</p>
            </AssetImage>
            <div className="quote">
                <span className="heading">Leadership Endorsement</span>
                <p>[Wren] contributes thoughtfully to architectural decisions involving rendering, API design, and backend services. [Their] experience creating
                intuitive interfaces, custom UI workflows, GIF animations, and SVG layouts helps [them] build engaging product experiences, while [their]
                attention to network efficiency and bundle size supports application performance.</p>
                <span className="source">VP of Operations, Eppendorf</span>
            </div>
        </div>
  );
}