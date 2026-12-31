export interface WorkcellDto {
    name: string,
    machines: MachineDto[],
    currentOverallStatus: string,
}

export interface MachineDto {
    workcellSequenceIndex: number,
    machineCode: string,
    machineType: string,
    targetCycleTimeSec: number,
    currentTool: Tool,
    currentCycleTime: number,
    goodPiecesToday: number,
    scrapPiecesToday: number,
    currentStatus: string,
    currentStatusSince: string
}

export interface Tool {
    toolCode: string,
    toolDescription: string,
    partitioningCount: number,
    targetPiecesPerCycle: number,
    totalCyclesRun: number,
    maxRatedCycles: number
}

export interface TelemetryRaw {
    recordedAtUtc: Date,
    status: string,
    goodPieces: number,
    scrapPieces: number,
    piecesPerCycle: number,
    cycleTimeSec: number
}

export interface MachineStatusEvent {
    status: string,
    startedAtUtc: string,
    endedAtUtc: string | null
}
