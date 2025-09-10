import { Link, useLocation } from "react-router-dom";
import { Button } from "@/components/ui/button";
import { ShoppingBag, Users, Package, Calendar, BarChart3, LogIn, UserPlus } from "lucide-react";
import { cn } from "@/lib/utils";

const Navbar = () => {
  const location = useLocation();
  
  const isActive = (path: string) => location.pathname === path;
  
  // Mock user authentication state - in real app, this would come from context/store
  const isLoggedIn = false;
  const isAdmin = true;

  const navItems = [
    { path: "/", label: "Home", icon: ShoppingBag, public: true },
    { path: "/products", label: "Products", icon: Package, public: false },
    { path: "/orders", label: "Orders", icon: ShoppingBag, public: false },
    { path: "/reservations", label: "Reservations", icon: Calendar, public: false },
    { path: "/dashboard", label: "Dashboard", icon: BarChart3, adminOnly: true },
  ];

  return (
    <nav className="bg-card border-b border-border shadow-subtle">
      <div className="container mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          {/* Logo */}
          <Link to="/" className="flex items-center space-x-3">
            <div className="w-8 h-8 bg-gradient-gold rounded-lg flex items-center justify-center">
              <ShoppingBag className="w-5 h-5 text-primary-foreground" />
            </div>
            <span className="text-xl font-bold text-primary">Sweet Dreams Bakery</span>
          </Link>

          {/* Navigation Links */}
          <div className="hidden md:flex items-center space-x-1">
            {navItems.map((item) => {
              if (!item.public && !isLoggedIn) return null;
              if (item.adminOnly && !isAdmin) return null;
              
              const Icon = item.icon;
              return (
                <Link key={item.path} to={item.path}>
                  <Button
                    variant={isActive(item.path) ? "secondary" : "ghost"}
                    className={cn(
                      "flex items-center space-x-2",
                      isActive(item.path) && "bg-bakery-rose text-primary"
                    )}
                  >
                    <Icon className="w-4 h-4" />
                    <span>{item.label}</span>
                  </Button>
                </Link>
              );
            })}
          </div>

          {/* Auth Buttons */}
          <div className="flex items-center space-x-2">
            {!isLoggedIn ? (
              <>
                <Link to="/login">
                  <Button variant="ghost" className="flex items-center space-x-2">
                    <LogIn className="w-4 h-4" />
                    <span>Login</span>
                  </Button>
                </Link>
                <Link to="/register">
                  <Button className="flex items-center space-x-2">
                    <UserPlus className="w-4 h-4" />
                    <span>Register</span>
                  </Button>
                </Link>
              </>
            ) : (
              <Button variant="outline">Logout</Button>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
};

export default Navbar;