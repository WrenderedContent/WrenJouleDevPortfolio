import { useEffect, useState } from 'react';
import type { WorkcellDto } from '../../types/api_objects/PizzaModels';
import { AssetImage } from '../components/AssetImage';

export function Demo_DataDashboard() {
    const [apiOnline, setApiOnline] = useState<boolean>(false);
    const [workcells, setWorkcells] = useState<WorkcellDto[] | null>(null);
    const constructionImagePath = "/placeholder/undraw_under-construction_c2y1.svg";

    // Function to check the DB connection
    async function checkDbConnection(controller: AbortController) {
        try {
            const response = await fetch('/simulator/check', {
                signal: controller.signal
            });

            if (!response.ok) {
                setApiOnline(false);
                return;
            }

            const result: boolean = await response.json();
            setApiOnline(result);
        } catch (err) {
            if ((err as Error).name !== 'AbortError') {
                setApiOnline(false);
            }
        }
    }

    // Function to get the list of workcells
    async function getWorkcells(controller: AbortController) {
        try {
            const response = await fetch('/simulator/info/workcells', {
                signal: controller.signal
            });

            if (!response.ok) {
                setWorkcells([]);
                return;
            }

            const result: WorkcellDto[] = await response.json();
            setWorkcells(result);
        } catch (err) {
            if ((err as Error).name !== 'AbortError') {
                setWorkcells([]);
            }
        }
    }

    // When any effect is used, call the endpoints to update data
    useEffect(() => {
        const controller = new AbortController();
        checkDbConnection(controller);
        getWorkcells(controller);

        return () => controller.abort();
    }, []); // Empty array ensures this is only run one time

    return (
        <div>
            <div className="quote">
                <span className="heading">Leadership Endorsement</span>
                <p>[Wren] transformed my initial ideas into [our internal platform], a powerful web application [they] designed, built, and implemented
                from the ground up. [It] has changed how our operations function day to day, become our go-to source for information, and set a new standard
                across our global operation.</p>
                <span className="source">VP of Operations, Eppendorf</span>
            </div>
            {apiOnline === null && <div className='connection-check'>Checking database connection...</div>}
            {apiOnline === true && <div className='connection-check good'>Database connected</div>}
            {apiOnline === false && <div className='connection-check bad'>Database disconnected</div>}

            <div className="clear"/>

            <AssetImage src={constructionImagePath} alt="Under Construction">
                <p>This is still a MAJOR work in progress! Eventually, it'll showcase my development experience and capabilities through an interactive,
                    mobile and desktop browser friendly web app. Right now, it's just showing primitive database access through Entity Framework.</p>
            </AssetImage>

            <h2>Workcells</h2>
            <ul>
            {workcells && workcells.map((w : WorkcellDto) => (
                // Always include a unique key prop in outermost element
                <li key={w.name}>
                    {w.name} contains machines:
                    <ul>
                        {w.machines.sort((a, b) => a.workcellSequenceIndex - b.workcellSequenceIndex).map(m => (
                            <li key={m.machineCode}>
                                {m.machineCode}: {m.machineType} with tool {m.currentTool?.toolCode ?? 'None'},
                                current status: {m.statusEvents.length > 0 ? (<span>
                                    <b>{m.statusEvents[0].status}</b>
                                    <span> since </span>
                                    <span>{new Date(m.statusEvents[0].startedAtUtc).toLocaleTimeString()}</span>
                                    </span>) : "Unknown"}
                            </li>
                        ))}
                    </ul>
                </li>
            ))}
            </ul>
        </div>
  );
}