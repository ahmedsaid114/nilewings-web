import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Btn, Card, Checkbox, Label, Logo, TextField } from '../components/ui'

export default function Register() {
  const [first, setFirst] = useState('Amir')
  const [last, setLast] = useState('Mansour')
  const [email, setEmail] = useState('amir.mansour@example.eg')
  const [mobile, setMobile] = useState('+20 100 555 0194')
  const [doc, setDoc] = useState('A29481029')
  const [password, setPassword] = useState('••••••••••••••')
  const [enroll, setEnroll] = useState(true)

  const previewName = `${first} ${last}`.trim().toUpperCase() || 'YOUR NAME'

  return (
    <div className="min-h-screen bg-[#FAFBFC]">
      <div className="mx-auto flex max-w-[1180px] items-center justify-between px-6 py-4">
        <Link to="/">
          <div className="flex items-center gap-2">
            <Logo />
            <div className="leading-none">
              <div className="text-[17px] font-extrabold tracking-tight text-navy">NileWings</div>
              <div className="mt-[4px] text-[8.5px] font-semibold uppercase tracking-wide2 text-ink-muted">
                Egypt Domestic Aviation
              </div>
            </div>
          </div>
        </Link>
        <Link to="/auth/signin" className="text-[11.5px] font-bold text-navy hover:underline">
          Already a member? Sign in →
        </Link>
      </div>

      <div className="mx-auto grid max-w-[1180px] grid-cols-1 gap-6 px-6 pb-12 lg:grid-cols-[1.15fr_0.85fr]">
        {/* Form */}
        <Card className="p-6">
          <h1 className="text-[21px] font-extrabold tracking-tight text-navy">Create Passenger Account</h1>
          <p className="mt-1 text-[12px] text-ink-muted">
            <span className="font-bold text-navy">Step 1 of 2</span> • Personal &amp; Contact Details
          </p>

          <div className="mt-6 grid grid-cols-2 gap-4">
            <TextField label="First Name (as on ID)" value={first} onChange={setFirst} />
            <TextField label="Last Name" value={last} onChange={setLast} />
            <TextField label="Email Address" value={email} onChange={setEmail} className="col-span-2" />
            <TextField label="Mobile Number (+20)" value={mobile} onChange={setMobile} />
            <TextField label="National ID / Passport" value={doc} onChange={setDoc} />
            <TextField label="Create Password" value={password} onChange={setPassword} type="password" className="col-span-2" />
          </div>

          <div className="mt-5">
            <Checkbox checked={enroll} onChange={setEnroll}>
              <span className="leading-relaxed">
                Enroll me automatically in NileWings Rewards (Blue Tier) and agree to the Terms of Carriage.
              </span>
            </Checkbox>
          </div>

          <Btn variant="terracotta" size="lg" className="mt-6 w-full">
            Complete Registration &amp; Claim 500 Pts
          </Btn>
        </Card>

        {/* Live loyalty card preview */}
        <div className="space-y-4">
          <div className="overflow-hidden rounded-lg border border-sand-line bg-white shadow-card">
            <div
              className="p-5"
              style={{ background: 'linear-gradient(135deg, #0D3B66 0%, #14497C 55%, #1F5C8F 100%)' }}
            >
              <div className="flex items-start justify-between">
                <div className="flex items-center gap-2">
                  <Logo size={22} />
                  <span className="text-[14px] font-extrabold tracking-tight text-white">NileWings</span>
                </div>
                <span className="rounded bg-white/15 px-2 py-[4px] text-[9px] font-bold uppercase tracking-label text-white">
                  Blue Tier
                </span>
              </div>

              <div className="mt-6">
                <Label className="!text-white/60">Member Name</Label>
                <div className="mt-1 text-[15px] font-extrabold uppercase tracking-wide text-white">{previewName}</div>
              </div>

              <div className="mt-5 flex items-end justify-between">
                <div>
                  <Label className="!text-white/60">Member ID</Label>
                  <div className="mt-1 text-[12px] font-bold tracking-wide text-white">NW-8841-209</div>
                </div>
                <div className="text-right">
                  <Label className="!text-white/60">Welcome Bonus</Label>
                  <div className="mt-1 text-[12px] font-extrabold text-sand">+500 PTS</div>
                </div>
              </div>
            </div>

            <div className="p-5">
              <div className="text-[13px] font-bold text-navy">Instant Blue Tier Privileges</div>
              <dl className="mt-3 divide-y divide-line">
                {[
                  ['Earn Rate', '10 pts per 100 EGP spent'],
                  ['Welcome Gift', '500 pts upon first booking'],
                  ['Seat Hold', '15-minute atomic seat lock'],
                  ['Digital Wallet', 'One-tap QR Boarding Pass'],
                ].map(([k, v]) => (
                  <div key={k} className="flex items-center justify-between gap-4 py-[9px]">
                    <dt className="text-[11px] font-semibold text-ink-muted">{k}</dt>
                    <dd className="text-right text-[11.5px] font-semibold text-navy">{v}</dd>
                  </div>
                ))}
              </dl>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
