import type { WorkcellDto } from '../../types/api_objects/PizzaModels';
import styles from "./PizzaLineDashboardCard.module.css";

export function PizzaLineDashboardCard(wc : WorkcellDto) {
  return (
    <div className={styles.card}>
        <div className={styles.header} data-status={wc.currentOverallStatus}>{wc.name}</div>
        <div className={styles.content}>
            <div className={styles.tools}>
                {wc.machines.map(m => (
                    m.currentTool && (
                        <div key={m.currentTool.toolCode} className={styles.eachTool}>
                            <div className={styles.toolName}>{m.currentTool.toolCode}</div>
                            <div className={styles.partitioning}>
                                {m.currentTool.partitioningCount} / {m.currentTool.targetPiecesPerCycle}
                            </div>
                            <div className={styles.toolDescr}>{m.currentTool.toolDescription}</div>
                        </div>
                    )
                ))}
            </div>
            <div className={styles.machines}>
                {wc.machines.sort((a, b) => a.workcellSequenceIndex - b.workcellSequenceIndex).map(m => (
                    <div key={m.machineCode} className={styles.eachMachine}>
                        <div className={styles.machineName}>
                            {m.machineType} {m.machineCode}
                        </div>
                        <div className={styles.statusText} data-status={m.currentStatus}>
                            {m.currentStatus} since {new Date(m.currentStatusSince).toLocaleTimeString()}
                        </div>
                        <div className={styles.cycleTime}>
                            {m.currentCycleTime} / {m.targetCycleTimeSec} sec
                        </div>
                        <div className={styles.goodParts}>{m.goodPiecesToday.toLocaleString('en-US', { maximumFractionDigits: 0})}</div>
                        <div className={styles.badParts}>{m.scrapPiecesToday.toLocaleString('en-US', { maximumFractionDigits: 0})}</div>
                    </div>
                ))}
            </div>
        </div>
    </div>
  );
}