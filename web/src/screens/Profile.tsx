import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Badge, Btn, Card, Label, TextField } from '../components/ui'
import { member, formatEgp } from '../mock/data'

export default function Profile() {
  const [first, setFirst] = useState(member.firstName)
  const [last, setLast] = useState(member.lastName)
  const [email, setEmail] = useState(member.email)
  const [phone, setPhone] = useState(member.phone)
  const [doc, setDoc] = useState(member.nationalId)
  const [expiry, setExpiry] = useState(member.documentExpiry)
  const [saved, setSaved] = useState(false)

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <div className="mx-auto max-w-[1180px] px-6 py-4">
        <Link to="/" className="text-[15px] font-extrabold tracking-tight text-navy">
          NileWings
        </Link>
      </div>

      <div className="mx-auto grid max-w-[1180px] grid-cols-1 gap-5 px-6 pb-10 lg:grid-cols-[300px_1fr]">
        {/* Sidebar */}
        <Card className="h-fit p-5">
          <Badge tone="sand">{member.tier} Tier</Badge>
          <div className="mt-3 text-[17px] font-extrabold text-navy">{member.name}</div>
          <div className="mt-[3px] text-[11px] text-ink-muted">Member since {member.memberSince}</div>

          <div className="mt-4 grid grid-cols-2 gap-3 border-t border-line pt-4">
            <div>
              <Label>ID Number</Label>
              <div className="mt-[3px] text-[11.5px] font-bold tracking-wide text-navy">{member.memberId}</div>
            </div>
            <div>
              <Label>Balance</Label>
              <div className="mt-[3px] text-[11.5px] font-extrabold text-terracotta">
                {formatEgp(member.points)} PTS
              </div>
            </div>
          </div>

          <div className="mt-5 border-t border-line pt-4">
            <Label className="mb-2">Account Navigation</Label>
            <ul className="space-y-1">
              {['Personal & Passport Info', 'Saved Payment Methods', 'Notification Preferences', 'Security & 2FA'].map(
                (item, i) => (
                  <li key={item}>
                    <span
                      className={`block rounded px-2 py-[7px] text-[11.5px] ${
                        i === 0 ? 'bg-sky-tint font-bold text-navy' : 'text-ink-muted'
                      }`}
                    >
                      {item}
                    </span>
                  </li>
                ),
              )}
            </ul>
          </div>
        </Card>

        {/* Form */}
        <Card className="p-6">
          <h1 className="text-[16px] font-extrabold text-navy">Passenger Identity &amp; Travel Preferences</h1>

          <div className="mt-5 grid grid-cols-2 gap-4">
            <TextField label="First Name" value={first} onChange={setFirst} />
            <TextField label="Last Name" value={last} onChange={setLast} />
            <TextField label="Email Address" value={email} onChange={setEmail} className="col-span-2" />
            <TextField label="Phone Number" value={phone} onChange={setPhone} className="col-span-2" />
            <div>
              <div className="mb-[6px]">
                <Label>Passport / National ID</Label>
              </div>
              <div className="flex items-center gap-2 rounded-md border border-line bg-white px-3 py-[9px]">
                <input
                  value={doc}
                  onChange={(e) => setDoc(e.target.value)}
                  className="w-full bg-transparent text-[13px] font-semibold text-navy focus:outline-none"
                />
                {member.documentVerified && (
                  <span className="shrink-0 text-[10px] font-bold text-emerald-600">(Verified ✓)</span>
                )}
              </div>
            </div>
            <TextField label="Document Expiry" value={expiry} onChange={setExpiry} />
          </div>

          <div className="mt-6">
            <div className="text-[12px] font-bold text-navy">Default Cabin Preferences</div>
            <div className="mt-3 grid grid-cols-3 gap-3">
              {[
                ['Seat Position', member.preferences.seat],
                ['Home Hub', member.preferences.hub],
                ['Meal', member.preferences.meal],
              ].map(([k, v]) => (
                <div key={k} className="rounded-md border border-line bg-white px-3 py-[9px]">
                  <Label className="mb-[4px]">{k}</Label>
                  <div className="text-[11.5px] font-semibold text-navy">{v}</div>
                </div>
              ))}
            </div>
          </div>

          <div className="mt-6 flex items-center gap-3">
            <Btn variant="navy" onClick={() => setSaved(true)}>
              Save Profile Changes
            </Btn>
            {saved && <span className="text-[11px] font-semibold text-emerald-600">Preferences saved</span>}
          </div>
        </Card>
      </div>
    </div>
  )
}
