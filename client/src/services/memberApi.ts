import type {
  CreateMemberRequest,
  Member,
  MemberQuery,
  PagedResult,
  UpdateMemberRequest,
} from '../types/member';

const API_BASE = import.meta.env.VITE_API_URL ?? '/api';

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const response = await fetch(`${API_BASE}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
    ...options,
  });

  if (!response.ok) {
    const errorBody = await response.json().catch(() => null);
    const message =
      errorBody?.message ??
      (Array.isArray(errorBody)
        ? errorBody.map((e: { errorMessage: string }) => e.errorMessage).join(', ')
        : `Request failed with status ${response.status}`);
    throw new Error(message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

export const memberApi = {
  getAll(query: MemberQuery = {}) {
    const params = new URLSearchParams();
    if (query.page) params.set('page', String(query.page));
    if (query.pageSize) params.set('pageSize', String(query.pageSize));
    if (query.search) params.set('search', query.search);
    if (query.status !== undefined) params.set('status', String(query.status));
    if (query.membershipType !== undefined) params.set('membershipType', String(query.membershipType));

    const qs = params.toString();
    return request<PagedResult<Member>>(`/members${qs ? `?${qs}` : ''}`);
  },

  getById(id: string) {
    return request<Member>(`/members/${id}`);
  },

  create(data: CreateMemberRequest) {
    return request<Member>('/members', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  update(id: string, data: UpdateMemberRequest) {
    return request<Member>(`/members/${id}`, {
      method: 'PUT',
      body: JSON.stringify(data),
    });
  },

  delete(id: string) {
    return request<void>(`/members/${id}`, { method: 'DELETE' });
  },
};
