import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { memberApi } from '../services/memberApi';
import {
  MemberStatus,
  MembershipType,
  memberStatusLabels,
  membershipTypeLabels,
  type Member,
} from '../types/member';
import './MembersPage.css';

export function MembersPage() {
  const [members, setMembers] = useState<Member[]>([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState<MemberStatus | ''>('');
  const [membershipType, setMembershipType] = useState<MembershipType | ''>('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadMembers = async () => {
    setLoading(true);
    setError(null);
    try {
      const result = await memberApi.getAll({
        page,
        pageSize: 10,
        search: search || undefined,
        status: status === '' ? undefined : status,
        membershipType: membershipType === '' ? undefined : membershipType,
      });
      setMembers(result.items);
      setTotalPages(result.totalPages);
      setTotalCount(result.totalCount);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load members');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    void loadMembers();
  }, [page, search, status, membershipType]);

  const handleDelete = async (id: string, name: string) => {
    if (!window.confirm(`Delete member ${name}?`)) return;
    try {
      await memberApi.delete(id);
      await loadMembers();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to delete member');
    }
  };

  return (
    <div className="members-page">
      <header className="page-header">
        <div>
          <h1>Membership Management</h1>
          <p>Manage member profiles, status, and membership types.</p>
        </div>
        <Link to="/members/new" className="btn btn-primary">
          + Add Member
        </Link>
      </header>

      <section className="filters card">
        <input
          type="search"
          placeholder="Search by name, email, or member number..."
          value={search}
          onChange={(e) => {
            setPage(1);
            setSearch(e.target.value);
          }}
        />
        <select
          value={status}
          onChange={(e) => {
            setPage(1);
            setStatus(e.target.value === '' ? '' : (Number(e.target.value) as MemberStatus));
          }}
        >
          <option value="">All statuses</option>
          {Object.entries(memberStatusLabels).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </select>
        <select
          value={membershipType}
          onChange={(e) => {
            setPage(1);
            setMembershipType(e.target.value === '' ? '' : (Number(e.target.value) as MembershipType));
          }}
        >
          <option value="">All membership types</option>
          {Object.entries(membershipTypeLabels).map(([value, label]) => (
            <option key={value} value={value}>
              {label}
            </option>
          ))}
        </select>
      </section>

      {error && <div className="alert error">{error}</div>}

      <section className="card table-card">
        {loading ? (
          <p className="muted">Loading members...</p>
        ) : members.length === 0 ? (
          <p className="muted">No members found. Add your first member to get started.</p>
        ) : (
          <table>
            <thead>
              <tr>
                <th>Member #</th>
                <th>Name</th>
                <th>Email</th>
                <th>Type</th>
                <th>Status</th>
                <th>Join Date</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {members.map((member) => (
                <tr key={member.id}>
                  <td>{member.memberNumber}</td>
                  <td>{member.fullName}</td>
                  <td>{member.email}</td>
                  <td>{membershipTypeLabels[member.membershipType]}</td>
                  <td>
                    <span className={`badge status-${member.status}`}>
                      {memberStatusLabels[member.status]}
                    </span>
                  </td>
                  <td>{new Date(member.joinDate).toLocaleDateString()}</td>
                  <td className="actions">
                    <Link to={`/members/${member.id}`}>View</Link>
                    <Link to={`/members/${member.id}/edit`}>Edit</Link>
                    <button type="button" onClick={() => void handleDelete(member.id, member.fullName)}>
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </section>

      <footer className="pagination">
        <span>
          Showing page {page} of {totalPages || 1} ({totalCount} members)
        </span>
        <div>
          <button type="button" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
            Previous
          </button>
          <button type="button" disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>
            Next
          </button>
        </div>
      </footer>
    </div>
  );
}
