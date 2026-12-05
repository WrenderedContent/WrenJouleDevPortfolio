import { DynamicCard } from '../components/DynamicCard';
import { AssetImage } from '../components/AssetImage';


export function HomePage() {

    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    return (
        <div>
            <title>Wren Joule - Dev</title>
            <p>Select one of the tiles below to view a demo project.</p>
            <br/>
            <br/>

            <div className="test">

                {/* LEFT */}
                <DynamicCard title="API Integration" path="/demo/integration" rotationOffset={-10} ariaLabel="Link to Demo page: Form Modernization" color="darkblue">
                    <AssetImage src={constructionImagePath} alt="Under Construction">
                        <p>Collecting data from external APIs is part of standard practice with any modern app. This demo will connect to a real REST API to service information.</p>
                    </AssetImage>
                </DynamicCard>
                
                {/* RIGHT */}
                <DynamicCard title="Form Modernization" path="/demo/modernize" rotationOffset={10} ariaLabel="Link to Demo page: Form Modernization" color="maroon">
                    <AssetImage src={constructionImagePath} alt="Under Construction">
                        <p>Clunky, outdated forms can prohibit or discourage users from using your product. In this demo, I will present a modernized rewrite of a WinForms style interface.</p>
                    </AssetImage>
                </DynamicCard>

                {/* CENTER -- The main one must be LAST so it appears in front */}
                <DynamicCard title="Interactive Data Dashboard" path="/demo/dashboard" rotationOffset={0} ariaLabel="Link to Demo page: Form Modernization" color="darkgreen">
                    <AssetImage src={constructionImagePath} alt="Under Construction">
                        <p>Data visualization is one of my specialties. In this demo, I will demonstrate using chart libraries combined with live data simulation.</p>
                    </AssetImage>
                </DynamicCard>
            </div>
        </div>
  );
}