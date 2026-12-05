import { AssetImage } from '../components/AssetImage';

export function Demo_FormModernization() {

    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    return (
        <div>
            <AssetImage src={constructionImagePath} alt="Under Construction">
                <p>Great stuff coming soon! This site will showcase my development experience and capabilities through an interactive,
                    mobile and desktop browser friendly web app.</p>
            </AssetImage>
        </div>
  );
}