export interface WorkcellDto {
    name: string;
    machines: MachineDto[];
}

export interface MachineDto {
    workcellSequenceIndex: number;
    machineCode: string;
    machineType: string;
    targetCycleTimeSec: number;
    currentTool: Tool;
}

export interface Tool {
    toolCode: string,
    partitioningCount: number,
    targetPiecesPerCycle: number,
    totalCyclesRun: number,
    maxRatedCycles: number
}