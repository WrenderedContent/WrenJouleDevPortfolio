export interface ForecastSummaryDto {
  zipCode: string;
  locationName: string;
  source: string;
  fetchedAt: string;
  periods: ForecastPeriodDto[];
}

export interface ForecastPeriodDto {
    name: string;
    temperature: number;
    temperatureUnit: string;
    shortForecast: string;
    detailedForecast: string;
    iconUrl: string;
}