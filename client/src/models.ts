export type LocationStatus = 'Ok' | 'NotFound' | 'Failed';

export interface Solicitor {
  key: string;
  listingKey: string;
  name: string;
  location: string;
  address: string;
  phone: string;
  website: string;
  profileUrl: string | null;
  rating: number | null;
  reviewCount: number;
}

export interface LocationSummary {
  location: string;
  status: LocationStatus;
  message: string | null;
  firmCount: number;
  averageRating: number | null;
  totalReviews: number;
}

export interface SearchReport {
  ranAtUtc: string;
  firmCount: number;
  averageRating: number | null;
  totalReviews: number;
  locations: LocationSummary[];
  topTen: Solicitor[];
  solicitors: Solicitor[];
}
