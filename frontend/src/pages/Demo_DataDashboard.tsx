import { AssetImage } from '../components/AssetImage';

export function Demo_DataDashboard() {

    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    return (
        <div>
            <AssetImage src={constructionImagePath} alt="Under Construction">
                <p>Great stuff coming soon! This site will showcase my development experience and capabilities through an interactive,
                    mobile and desktop browser friendly web app.</p>
            </AssetImage>
            <div className="quote">
                <span className="heading">Leadership Endorsement</span>
                <p>[Wren] transformed my initial ideas into [our internal platform], a powerful web application [they] designed, built, and implemented
                from the ground up. [It] has changed how our operations function day to day, becoe our go-to source for information, and set a new standard
                across our global operation.</p>
                <span className="source">VP of Operations, Eppendorf</span>
            </div>
        </div>
  );
}