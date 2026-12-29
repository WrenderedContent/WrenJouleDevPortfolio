export interface WorkcellDto {
    name: string,
    machines: MachineDto[];
}

export interface MachineDto {
    workcellSequenceIndex: number,
    machineCode: string,
    machineType: string,
    targetCycleTimeSec: number,
    currentTool: Tool,
    statusEvents: MachineStatusEvent[],
    rawTelemetry: TelemetryRaw[];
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
