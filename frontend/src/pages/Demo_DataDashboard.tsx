import { useEffect, useState, useRef } from 'react';
import type { WorkcellDto } from '../../types/api_objects/PizzaModels';
import { AssetImage } from '../components/AssetImage';
import { PizzaLineDashboardCard } from '../components/PizzaLineDashboardCard';

export function Demo_DataDashboard() {
    const [apiOnline, setApiOnline] = useState<boolean>(false);
    const [displayedError, setDisplayedError] = useState<string | null>(null);
    const [workcells, setWorkcells] = useState<WorkcellDto[] | null>(null);
    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";
    const lastJsonWorkcellDataRef = useRef<string>('');

    useEffect(() => {
        const cts = new AbortController();

        // Function to check the DB connection
        async function checkDbConnection(): Promise<boolean> {
            try {
                const response = await fetch('/simulator/check', {
                    signal: cts.signal
                });

                if (!response.ok) {
                    setDisplayedError("Unable to connect to database");
                    return false;
                }

                const result: boolean = await response.json();
                setDisplayedError(null);
                return result;

            } catch (err) {
                if ((err as Error).name !== 'AbortError') {
                    setDisplayedError("Database connection failed: " + (err as Error).name);
                }
                return false;
            }
        }

        // Function to get the list of workcells
        async function getWorkcells() {
            try {
                const response = await fetch('/simulator/info/workcells', {
                    signal: cts.signal
                });

                if (!response.ok) {
                    setWorkcells([]);
                    setDisplayedError("Error fetching workcell data");
                    return;
                }

                const result: WorkcellDto[] = await response.json();
                setDisplayedError(null);

                // Only update React state if the payload actually changed
                const serialized = JSON.stringify(result);
                if (serialized != lastJsonWorkcellDataRef.current){
                    lastJsonWorkcellDataRef.current = serialized;
                    setWorkcells(result);
                }
            } catch (err) {
                if ((err as Error).name !== 'AbortError') {
                    setWorkcells([]);
                    setDisplayedError("API call failed: " + (err as Error).name);
                }
            }
        }

        // Check DB first, then fetch workcells immediately and on interval
        const poll = async () => {
            const isOnline = await checkDbConnection();
            setApiOnline(isOnline);

            if (isOnline) await getWorkcells();
        }

        poll();
        const timerId = setInterval(poll, 3000);

        return () => {
            clearInterval(timerId);
            cts.abort();
        }
    }, []);

    return (
        <div>
            <div className="quote">
                <span className="heading">Leadership Endorsement</span>
                <p>[Wren] transformed my initial ideas into [our internal platform], a powerful web application [they] designed, built, and implemented
                from the ground up. [It] has changed how our operations function day to day, become our go-to source for information, and set a new standard
                across our global operation.</p>
                <span className="source">VP of Operations, Eppendorf</span>
            </div>

            {/* Connection status and error */}
            <div>
                {apiOnline === null && <div className='connection-check'>Checking database connection...</div>}
                {apiOnline === true && <div className='connection-check good'>Database connected</div>}
                {apiOnline === false && <div className='connection-check bad'>Database disconnected</div>}
                <div className='error-text'>{displayedError}</div>
            </div>

            <div className="clear"/>

            <AssetImage src={constructionImagePath} alt="Under Construction">
                <p>This is still a MAJOR work in progress! Eventually, it'll showcase my development experience and capabilities through an interactive,
                    mobile and desktop browser friendly web app. Right now, it's just showing primitive database access through Entity Framework.</p>
            </AssetImage>

            <h2>Workcells</h2>
            <div className="flex">
            {workcells && workcells.sort((a, b) => a.name.localeCompare(b.name)).map((w : WorkcellDto) => (
                
                // Always include a unique key prop in outermost element
                <PizzaLineDashboardCard key={w.name} machines={w.machines} currentOverallStatus={w.currentOverallStatus} name={w.name}/>
            ))}
            </div>
        </div>
  );
}