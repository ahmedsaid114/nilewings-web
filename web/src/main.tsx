import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import './index.css'

import SignIn from './screens/SignIn'
import Register from './screens/Register'
import Home from './screens/Home'
import PopularRoutes from './screens/PopularRoutes'
import SearchResults from './screens/SearchResults'
import SeatMap from './screens/SeatMap'
import Checkout from './screens/Checkout'
import BoardingPass from './screens/BoardingPass'
import MyTrips from './screens/MyTrips'
import Profile from './screens/Profile'
import Rewards from './screens/Rewards'
import AdminDashboard from './screens/AdminDashboard'

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/auth/signin" element={<SignIn />} />
        <Route path="/auth/register" element={<Register />} />
        <Route path="/routes/popular" element={<PopularRoutes />} />
        <Route path="/flights/search" element={<SearchResults />} />
        <Route path="/booking/seat-map" element={<SeatMap />} />
        <Route path="/booking/checkout" element={<Checkout />} />
        <Route path="/tickets/:pnr/boarding-pass" element={<BoardingPass />} />
        <Route path="/account/trips" element={<MyTrips />} />
        <Route path="/account/profile" element={<Profile />} />
        <Route path="/loyalty/rewards-ledger" element={<Rewards />} />
        <Route path="/admin/operations/dashboard" element={<AdminDashboard />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  </React.StrictMode>,
)
