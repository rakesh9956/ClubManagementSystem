import { type FormEvent, useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { memberApi } from '../services/memberApi';
import {
  MemberStatus,
  MembershipType,
  memberStatusLabels,
  membershipTypeLabels,
  type CreateMemberRequest,
} from '../types/member';
import './MemberFormPage.css';

const emptyForm: CreateMemberRequest = {
  memberNumber: '',
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  dateOfBirth: '',
  membershipType: MembershipType.Full,
  status: MemberStatus.Pending,
  joinDate: new Date().toISOString().slice(0, 10),
  expirationDate: '',
  addressLine1: '',
  addressLine2: '',
  city: '',
  state: '',
  postalCode: '',
  country: '',
  notes: '',
};

function toDateInput(value?: string) {
  return value ? value.slice(0, 10) : '';
}

export function MemberFormPage() {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const [form, setForm] = useState<CreateMemberRequest>(emptyForm);
  const [loading, setLoading] = useState(isEdit);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!id) return;

    const loadMember = async () => {
      setLoading(true);
      try {
        const member = await memberApi.getById(id);
        setForm({
          memberNumber: member.memberNumber,
          firstName: member.firstName,
          lastName: member.lastName,
          email: member.email,
          phone: member.phone ?? '',
          dateOfBirth: toDateInput(member.dateOfBirth),
          membershipType: member.membershipType,
          status: member.status,
          joinDate: toDateInput(member.joinDate),
          expirationDate: toDateInput(member.expirationDate),
          addressLine1: member.addressLine1 ?? '',
          addressLine2: member.addressLine2 ?? '',
          city: member.city ?? '',
          state: member.state ?? '',
          postalCode: member.postalCode ?? '',
          country: member.country ?? '',
          notes: member.notes ?? '',
        });
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load member');
      } finally {
        setLoading(false);
      }
    };

    void loadMember();
  }, [id]);

  const updateField = <K extends keyof CreateMemberRequest>(key: K, value: CreateMemberRequest[K]) => {
    setForm((prev) => ({ ...prev, [key]: value }));
  };

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault();
    setSaving(true);
    setError(null);

    const payload: CreateMemberRequest = {
      ...form,
      phone: form.phone || undefined,
      dateOfBirth: form.dateOfBirth || undefined,
      expirationDate: form.expirationDate || undefined,
      addressLine1: form.addressLine1 || undefined,
      addressLine2: form.addressLine2 || undefined,
      city: form.city || undefined,
      state: form.state || undefined,
      postalCode: form.postalCode || undefined,
      country: form.country || undefined,
      notes: form.notes || undefined,
    };

    try {
      if (isEdit && id) {
        await memberApi.update(id, payload);
        navigate(`/members/${id}`);
      } else {
        const created = await memberApi.create(payload);
        navigate(`/members/${created.id}`);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to save member');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <p className="muted">Loading member...</p>;
  }

  return (
    <div className="member-form-page">
      <header className="page-header">
        <div>
          <h1>{isEdit ? 'Edit Member' : 'Add Member'}</h1>
          <p>Keep member records accurate and up to date.</p>
        </div>
        <Link to="/members" className="btn btn-secondary">
          Back to list
        </Link>
      </header>

      {error && <div className="alert error">{error}</div>}

      <form className="card form-grid" onSubmit={(e) => void handleSubmit(e)}>
        <h2>Profile</h2>
        <label>
          Member Number
          <input required value={form.memberNumber} onChange={(e) => updateField('memberNumber', e.target.value)} />
        </label>
        <label>
          First Name
          <input required value={form.firstName} onChange={(e) => updateField('firstName', e.target.value)} />
        </label>
        <label>
          Last Name
          <input required value={form.lastName} onChange={(e) => updateField('lastName', e.target.value)} />
        </label>
        <label>
          Email
          <input required type="email" value={form.email} onChange={(e) => updateField('email', e.target.value)} />
        </label>
        <label>
          Phone
          <input value={form.phone ?? ''} onChange={(e) => updateField('phone', e.target.value)} />
        </label>
        <label>
          Date of Birth
          <input type="date" value={form.dateOfBirth ?? ''} onChange={(e) => updateField('dateOfBirth', e.target.value)} />
        </label>

        <h2>Membership</h2>
        <label>
          Membership Type
          <select
            value={form.membershipType}
            onChange={(e) => updateField('membershipType', Number(e.target.value) as MembershipType)}
          >
            {Object.entries(membershipTypeLabels).map(([value, label]) => (
              <option key={value} value={value}>
                {label}
              </option>
            ))}
          </select>
        </label>
        <label>
          Status
          <select value={form.status} onChange={(e) => updateField('status', Number(e.target.value) as MemberStatus)}>
            {Object.entries(memberStatusLabels).map(([value, label]) => (
              <option key={value} value={value}>
                {label}
              </option>
            ))}
          </select>
        </label>
        <label>
          Join Date
          <input required type="date" value={form.joinDate} onChange={(e) => updateField('joinDate', e.target.value)} />
        </label>
        <label>
          Expiration Date
          <input type="date" value={form.expirationDate ?? ''} onChange={(e) => updateField('expirationDate', e.target.value)} />
        </label>

        <h2>Address</h2>
        <label className="full-width">
          Address Line 1
          <input value={form.addressLine1 ?? ''} onChange={(e) => updateField('addressLine1', e.target.value)} />
        </label>
        <label className="full-width">
          Address Line 2
          <input value={form.addressLine2 ?? ''} onChange={(e) => updateField('addressLine2', e.target.value)} />
        </label>
        <label>
          City
          <input value={form.city ?? ''} onChange={(e) => updateField('city', e.target.value)} />
        </label>
        <label>
          State
          <input value={form.state ?? ''} onChange={(e) => updateField('state', e.target.value)} />
        </label>
        <label>
          Postal Code
          <input value={form.postalCode ?? ''} onChange={(e) => updateField('postalCode', e.target.value)} />
        </label>
        <label>
          Country
          <input value={form.country ?? ''} onChange={(e) => updateField('country', e.target.value)} />
        </label>

        <label className="full-width">
          Notes
          <textarea rows={4} value={form.notes ?? ''} onChange={(e) => updateField('notes', e.target.value)} />
        </label>

        <div className="form-actions full-width">
          <button type="submit" className="btn btn-primary" disabled={saving}>
            {saving ? 'Saving...' : isEdit ? 'Update Member' : 'Create Member'}
          </button>
        </div>
      </form>
    </div>
  );
}
