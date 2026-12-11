import { Carousel } from '../components/Carousel';
import { DynamicCard } from '../components/DynamicCard';
import { AssetImage } from '../components/AssetImage';


export function HomePage() {

    const weatherImagePath = "/placeholder/undraw_weather-app_4cp0.svg";
    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    return (
        <div>
            <title>Wren Joule - Dev</title>

            <div className="bannerText">
                <div>
                    <span className="left">Dare to</span>
                    <span className="right">dream</span>
                </div>
                <div>
                    <span className="left">Dare to be</span>
                    <span className="right">different</span>
                </div>
            </div>

            <p style={{"textAlign": "center"} as React.CSSProperties}>Select one of the tiles below to view a demo project page.</p>

            <Carousel fanRotation={10}>
                {/* LEFT */}
                <DynamicCard title="API Integration" path="/demo/integration" ariaLabel="Link to Demo page: Form Modernization" color="var(--color1)">
                    <AssetImage src={weatherImagePath} alt="Weather API">
                        <p>Collecting data from external APIs is part of standard practice with any modern app. This demo connects to two real REST APIs to service information.</p>
                    </AssetImage>
                </DynamicCard>
                
                {/* RIGHT */}
                <DynamicCard title="Form Modernization" path="/demo/modernize" ariaLabel="Link to Demo page: Form Modernization" color="var(--color2)">
                    <AssetImage src={constructionImagePath} alt="Under Construction">
                        <p>Clunky, outdated forms can prohibit or discourage users from using your product. In this demo, I will present a modernized rewrite of a WinForms style interface.</p>
                    </AssetImage>
                </DynamicCard>

                {/* CENTER -- The main one must be LAST so it appears in front */}
                <DynamicCard title="Interactive Data Dashboard" path="/demo/dashboard" ariaLabel="Link to Demo page: Form Modernization" color="var(--color3)">
                    <AssetImage src={constructionImagePath} alt="Under Construction">
                        <p>Data visualization is one of my specialties. In this demo, I will demonstrate using chart libraries combined with live data simulation.</p>
                    </AssetImage>
                </DynamicCard>
            </Carousel>
        </div>
  );
}