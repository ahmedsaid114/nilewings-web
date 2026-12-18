import { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { Btn, Checkbox, Logo, TextField } from '../components/ui'
import { member } from '../mock/data'

export default function SignIn() {
  const navigate = useNavigate()
  const [email, setEmail] = useState(member.email)
  const [password, setPassword] = useState('••••••••••••••')
  const [keep, setKeep] = useState(true)

  return (
    <div className="flex min-h-screen bg-white">
      {/* Brand panel */}
      <aside
        className="relative hidden w-[46%] shrink-0 flex-col justify-between p-9 lg:flex"
        style={{
          background:
            'linear-gradient(180deg, #0D3B66 0%, #10406E 34%, #3E6E8C 62%, #A99C88 84%, #E8D1B5 100%)',
        }}
      >
        <div className="flex items-center gap-2">
          <Logo size={26} />
          <div className="leading-none">
            <div className="text-[17px] font-extrabold tracking-tight text-white">NileWings</div>
            <div className="mt-[4px] text-[8.5px] font-semibold uppercase tracking-wide2 text-white/75">
              Egypt Domestic Aviation
            </div>
          </div>
        </div>

        <div className="mx-auto w-full max-w-[330px] rounded-lg border border-white/25 bg-white/10 p-5 backdrop-blur-[2px]">
          <h2 className="text-[19px] font-extrabold leading-snug text-white">
            Fly Across the Nile Valley in Effortless Comfort
          </h2>
          <p className="mt-2 text-[12px] leading-relaxed text-white/85">
            Direct daily flights connecting Cairo, Aswan, Luxor, Hurghada, and Sharm El-Sheikh with instant digital
            boarding.
          </p>
        </div>

        <div className="border-t border-white/30 pt-4">
          <div className="text-[11px] font-bold text-white">Aswan (ASW) • Upper Egypt Hub</div>
          <div className="mt-[3px] text-[11px] text-white/75">Average flight time from Cairo: 1h 25m</div>
        </div>
      </aside>

      {/* Form */}
      <main className="flex flex-1 items-center justify-center px-6 py-12">
        <div className="w-full max-w-[380px]">
          <h1 className="text-[27px] font-extrabold tracking-tight text-navy">Welcome Back</h1>
          <p className="mt-2 text-[12.5px] leading-relaxed text-ink-muted">
            Sign in to manage bookings, select seats, and redeem NileWings points.
          </p>

          <div className="mt-7 space-y-4">
            <TextField label="Email Address" value={email} onChange={setEmail} type="email" />
            <TextField
              label="Password"
              value={password}
              onChange={setPassword}
              type="password"
              trailing={
                <button className="text-[10.5px] font-bold text-terracotta hover:underline">Forgot Password?</button>
              }
            />
            <Checkbox checked={keep} onChange={setKeep}>
              Keep me signed in on this device
            </Checkbox>
            <Btn variant="navy" size="lg" className="w-full" onClick={() => navigate('/')}>
              Sign in to NileWings
            </Btn>
          </div>

          <div className="mt-5 flex items-start gap-3 rounded-md border border-sky/50 bg-sky-tint p-3">
            <span className="mt-[1px] inline-flex h-[30px] w-[34px] shrink-0 flex-col items-center justify-center rounded bg-navy leading-none">
              <span className="text-[7px] font-bold tracking-wide2 text-white">BLUE</span>
              <span className="mt-[2px] text-[7px] font-bold tracking-wide2 text-white">TIER</span>
            </span>
            <p className="text-[11px] leading-relaxed text-navy">
              <span className="font-bold">New to NileWings?</span> Create an account for automatic Blue Tier enrollment
              &amp; 500 welcome points.
            </p>
          </div>

          <p className="mt-6 text-center text-[11.5px] text-ink-muted">
            Don&apos;t have an account?{' '}
            <Link to="/auth/register" className="font-bold text-navy hover:underline">
              Register Now <span aria-hidden>→</span>
            </Link>
          </p>
        </div>
      </main>
    </div>
  )
}
