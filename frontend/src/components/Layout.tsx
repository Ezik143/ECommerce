import { useState } from 'react';
import { Outlet, Link, useLocation } from 'react-router-dom';
import { Bars3Icon, XMarkIcon, ShoppingCartIcon, ChevronDownIcon } from '@heroicons/react/20/solid';
import { Menu, Transition } from '@headlessui/react';
import { Fragment } from 'react';
import { useAuth } from '../hooks/useSupabaseAuth';
import { useUserProfile } from '../hooks/useUserProfile';
import { useCart } from '../hooks/useCart';
import { ThemeToggle } from './ui/ThemeToggle';
import LoginButton from './LoginButton';

const NavLink = ({ to, label, onClick }: { to: string; label: string; onClick?: () => void }) => {
  const location = useLocation();
  const isActive = location.pathname === to;
  return (
    <Link
      to={to}
      className={`nav-link ${isActive ? 'active' : ''}`}
      onClick={onClick}
    >
      {label}
    </Link>
  );
};

const sellerLinks = [
  { to: '/seller/dashboard', label: 'Dashboard' },
  { to: '/seller/products', label: 'My Products' },
  { to: '/seller/orders', label: 'My Orders' },
];

const Layout = () => {
  const { isAuthenticated } = useAuth();
  const { profile } = useUserProfile();
  const { itemCount } = useCart();
  const location = useLocation();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  const isPublicRoute = location.pathname === '/' || location.pathname === '/callback' || location.pathname === '/login' || location.pathname === '/register';

  const isCustomer = profile?.role === 'Customer';
  const isSeller = profile?.role === 'Seller';

  const customerLinks = [
    { to: '/products', label: 'Products' },
    { to: '/categories', label: 'Categories' },
    { to: '/cart', label: `Cart (${itemCount})` },
    { to: '/orders', label: 'Orders' },
    { to: '/addresses', label: 'Addresses' },
  ];

  const navLinks = isCustomer ? customerLinks : isSeller ? sellerLinks : [];

  return (
    <div className="min-h-screen flex flex-col bg-canvas text-text-primary font-body">
      {!isPublicRoute && (
        <header className="sticky top-0 z-50 w-full border-b border-border-light bg-canvas transition-all duration-300">
          <div className="container mx-auto flex items-center justify-between h-16 px-4 sm:px-6 lg:px-8">
            <div className="flex items-center gap-8">
              <Link to="/dashboard" className="font-heading text-xl font-bold text-accent-gold no-underline shrink-0 hover:opacity-90 transition-opacity">
                Kintsugi
              </Link>
              {isAuthenticated && (
                <nav className="hidden md:flex items-center gap-6">
                  {navLinks.map((link) => (
                    <NavLink key={link.label} {...link} />
                  ))}
                </nav>
              )}
            </div>

            <div className="flex items-center gap-3 sm:gap-4">
              <ThemeToggle />
              {isAuthenticated && (
                <>
                  {isCustomer && (
                    <Link to="/cart" className="relative p-2 text-text-secondary hover:text-accent-gold transition-colors duration-200 group">
                      <ShoppingCartIcon className="w-6 h-6" />
                      {itemCount > 0 && (
                        <span className="absolute -top-1 -right-1 bg-accent-gold text-canvas text-[10px] font-bold w-5 h-5 flex items-center justify-center rounded-full ring-2 ring-canvas">
                          {itemCount > 99 ? '99+' : itemCount}
                        </span>
                      )}
                    </Link>
                  )}
                  <Menu as="div" className="hidden md:block relative">
                    <Menu.Button
                      className="flex items-center gap-1.5 px-3 py-1.5 rounded-md text-text-secondary text-sm font-medium group transition-all duration-200 border-0"
                      style={{ backgroundColor: 'var(--bg-secondary, #2A2422)' }}
                    >
                      <span className="text-accent-gold font-medium truncate max-w-[120px]">
                        {profile?.name || profile?.email}
                      </span>
                      <ChevronDownIcon className="w-4 h-4 opacity-70 group-hover:opacity-100 transition-opacity" />
                    </Menu.Button>
                    <Transition
                      as={Fragment}
                      enter="transition ease-out duration-200"
                      enterFrom="transform opacity-0 scale-95"
                      enterTo="transform opacity-100 scale-100"
                      leave="transition ease-in duration-150"
                      leaveFrom="transform opacity-100 scale-100"
                      leaveTo="transform opacity-0 scale-95"
                    >
                      <Menu.Items
                        className="absolute right-0 mt-2 w-48 origin-top-right rounded-lg shadow-xl py-1 outline-none ring-1"
                        style={{ backgroundColor: 'var(--bg-card, #332D2A)', border: '1px solid var(--border, #4A3F3A)' }}
                      >
                        <div className="px-4 py-3 border-b border-border-light">
                          <p className="text-sm font-medium text-text-primary truncate">
                            {profile?.name || profile?.email}
                          </p>
                          <p className="text-xs text-text-muted">{profile?.role}</p>
                        </div>
                        <Menu.Item>
                          {({ active }) => (
                              <Link
                                to="/dashboard"
                                className={`${active
                                  ? 'text-accent-gold'
                                  : 'text-text-secondary hover:text-text-primary'
                                } block px-4 py-2 text-sm transition-colors`}
                              >
                                Dashboard
                              </Link>
                          )}
                        </Menu.Item>
                        <Menu.Item>
                          <div className="px-4 py-2">
                            <LoginButton />
                          </div>
                        </Menu.Item>
                      </Menu.Items>
                    </Transition>
                  </Menu>
                  <button
                    className="md:hidden p-2 text-text-secondary hover:text-text-primary transition-colors"
                    type="button"
                    onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
                    aria-label="Toggle menu"
                  >
                    {mobileMenuOpen ? <XMarkIcon className="w-6 h-6" /> : <Bars3Icon className="w-6 h-6" />}
                  </button>
                </>
              )}
            </div>
          </div>

          {mobileMenuOpen && (
            <div className="md:hidden border-t border-border-light bg-bg-card animate-fade-in">
              <div className="p-4 flex flex-col gap-3">
                {navLinks.map((link) => (
                  <NavLink key={link.label} {...link} onClick={() => setMobileMenuOpen(false)} />
                ))}
                <NavLink to="/dashboard" label="Dashboard" onClick={() => setMobileMenuOpen(false)} />
                <div className="flex items-center justify-between pt-3 border-t border-border-light">
                  <LoginButton />
                  <ThemeToggle />
                </div>
              </div>
            </div>
          )}
        </header>
      )}
      <main className="container mx-auto px-4 sm:px-6 lg:px-8 py-8 flex-1">
        <Outlet />
      </main>
      <footer className="border-t border-border-light py-6 text-center text-xs text-text-muted font-medium tracking-wide">
        Kintsugi &middot; curated commerce
      </footer>
    </div>
  );
};

export default Layout;