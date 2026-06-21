import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { memberApi } from '../services/memberApi';
import { memberStatusLabels, membershipTypeLabels, type Member } from '../types/member';
import './MemberDetailPage.css';

export function MemberDetailPage() {
  const { id } = useParams();
  const [member, setMember] = useState<Member | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;

    const loadMember = async () => {
      setLoading(true);
      try {
        setMember(await memberApi.getById(id));
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load member');
      } finally {
        setLoading(false);
      }
    };

    void loadMember();
  }, [id]);

  if (loading) return <p className="muted">Loading member details...</p>;
  if (error) return <div className="alert error">{error}</div>;
  if (!member) return <div className="alert error">Member not found.</div>;

  return (
    <div className="member-detail-page">
      <header className="page-header">
        <div>
          <h1>{member.fullName}</h1>
          <p>
            Member #{member.memberNumber} · {membershipTypeLabels[member.membershipType]}
          </p>
        </div>
        <div className="header-actions">
          <Link to={`/members/${member.id}/edit`} className="btn btn-primary">
            Edit
          </Link>
          <Link to="/members" className="btn btn-secondary">
            Back to list
          </Link>
        </div>
      </header>

      <section className="card detail-grid">
        <div>
          <h3>Contact</h3>
          <p>
            <strong>Email:</strong> {member.email}
          </p>
          <p>
            <strong>Phone:</strong> {member.phone || '—'}
          </p>
          <p>
            <strong>Date of Birth:</strong>{' '}
            {member.dateOfBirth ? new Date(member.dateOfBirth).toLocaleDateString() : '—'}
          </p>
        </div>

        <div>
          <h3>Membership</h3>
          <p>
            <strong>Status:</strong> {memberStatusLabels[member.status]}
          </p>
          <p>
            <strong>Join Date:</strong> {new Date(member.joinDate).toLocaleDateString()}
          </p>
          <p>
            <strong>Expiration:</strong>{' '}
            {member.expirationDate ? new Date(member.expirationDate).toLocaleDateString() : '—'}
          </p>
        </div>

        <div className="full-width">
          <h3>Address</h3>
          <p>
            {[member.addressLine1, member.addressLine2, member.city, member.state, member.postalCode, member.country]
              .filter(Boolean)
              .join(', ') || '—'}
          </p>
        </div>

        <div className="full-width">
          <h3>Notes</h3>
          <p>{member.notes || '—'}</p>
        </div>
      </section>
    </div>
  );
}
