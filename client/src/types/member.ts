export const MemberStatus = {
  Pending: 0,
  Active: 1,
  Inactive: 2,
  Suspended: 3,
} as const;

export type MemberStatus = (typeof MemberStatus)[keyof typeof MemberStatus];

export const MembershipType = {
  Full: 0,
  Social: 1,
  Junior: 2,
  Corporate: 3,
  Honorary: 4,
} as const;

export type MembershipType = (typeof MembershipType)[keyof typeof MembershipType];

export interface Member {
  id: string;
  memberNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phone?: string;
  dateOfBirth?: string;
  membershipType: MembershipType;
  status: MemberStatus;
  joinDate: string;
  expirationDate?: string;
  addressLine1?: string;
  addressLine2?: string;
  city?: string;
  state?: string;
  postalCode?: string;
  country?: string;
  notes?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateMemberRequest {
  memberNumber: string;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  dateOfBirth?: string;
  membershipType: MembershipType;
  status: MemberStatus;
  joinDate: string;
  expirationDate?: string;
  addressLine1?: string;
  addressLine2?: string;
  city?: string;
  state?: string;
  postalCode?: string;
  country?: string;
  notes?: string;
}

export type UpdateMemberRequest = CreateMemberRequest;

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface MemberQuery {
  page?: number;
  pageSize?: number;
  search?: string;
  status?: MemberStatus;
  membershipType?: MembershipType;
}

export const memberStatusLabels: Record<MemberStatus, string> = {
  [MemberStatus.Pending]: 'Pending',
  [MemberStatus.Active]: 'Active',
  [MemberStatus.Inactive]: 'Inactive',
  [MemberStatus.Suspended]: 'Suspended',
};

export const membershipTypeLabels: Record<MembershipType, string> = {
  [MembershipType.Full]: 'Full',
  [MembershipType.Social]: 'Social',
  [MembershipType.Junior]: 'Junior',
  [MembershipType.Corporate]: 'Corporate',
  [MembershipType.Honorary]: 'Honorary',
};
