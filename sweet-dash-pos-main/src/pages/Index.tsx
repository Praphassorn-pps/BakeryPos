import Navbar from "@/components/Navbar";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { ShoppingBag, Calendar, Package } from "lucide-react";
import bakeryHero from "@/assets/bakery-hero.jpg";
import bakeryProducts from "@/assets/bakery-products.jpg";
import { Link } from "react-router-dom";

const Index = () => {
  return (
    <div className="min-h-screen bg-gradient-subtle">
      <Navbar />
      
      {/* Hero Section */}
      <section className="relative h-96 md:h-[600px] overflow-hidden">
        <img 
          src={bakeryHero}
          alt="Fresh artisan bakery with golden croissants and pastries"
          className="w-full h-full object-cover"
        />
        <div className="absolute inset-0 bg-gradient-to-r from-primary/80 via-primary/40 to-transparent" />
        <div className="absolute inset-0 flex items-center">
          <div className="container mx-auto px-4">
            <div className="max-w-2xl text-primary-foreground">
              <h1 className="text-4xl md:text-6xl font-bold mb-4">Sweet Dreams Bakery</h1>
              <p className="text-lg md:text-xl mb-8 opacity-90">
                Fresh baked goods made with love every morning. From artisan breads to delicate pastries.
              </p>
              <div className="flex flex-wrap gap-4">
                <Link to="/products">
                  <Button size="lg" variant="secondary" className="shadow-glow">
                    <Package className="w-5 h-5 mr-2" />
                    View Products
                  </Button>
                </Link>
                <Link to="/reservations">
                  <Button size="lg" variant="outline" className="bg-white/10 border-white/20 text-white hover:bg-white/20">
                    <Calendar className="w-5 h-5 mr-2" />
                    Make Reservation
                  </Button>
                </Link>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="py-16">
        <div className="container mx-auto px-4">
          <div className="text-center mb-12">
            <h2 className="text-3xl font-bold mb-4">What We Offer</h2>
            <p className="text-muted-foreground max-w-2xl mx-auto">
              From daily fresh bread to custom celebration cakes, we create memorable experiences with every bite.
            </p>
          </div>
          
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            <Card className="shadow-warm">
              <CardContent className="p-6 text-center">
                <div className="w-12 h-12 bg-gradient-gold rounded-full flex items-center justify-center mx-auto mb-4">
                  <ShoppingBag className="w-6 h-6 text-primary-foreground" />
                </div>
                <h3 className="text-xl font-semibold mb-2">Fresh Daily</h3>
                <p className="text-muted-foreground">All our products are baked fresh every morning using premium ingredients.</p>
              </CardContent>
            </Card>
            
            <Card className="shadow-warm">
              <CardContent className="p-6 text-center">
                <div className="w-12 h-12 bg-gradient-gold rounded-full flex items-center justify-center mx-auto mb-4">
                  <Calendar className="w-6 h-6 text-primary-foreground" />
                </div>
                <h3 className="text-xl font-semibold mb-2">Custom Orders</h3>
                <p className="text-muted-foreground">Special occasions deserve special treats. Place custom orders for cakes and pastries.</p>
              </CardContent>
            </Card>
            
            <Card className="shadow-warm">
              <CardContent className="p-6 text-center">
                <div className="w-12 h-12 bg-gradient-gold rounded-full flex items-center justify-center mx-auto mb-4">
                  <Package className="w-6 h-6 text-primary-foreground" />
                </div>
                <h3 className="text-xl font-semibold mb-2">Quality Products</h3>
                <p className="text-muted-foreground">From artisan breads to delicate pastries, we maintain the highest standards.</p>
              </CardContent>
            </Card>
          </div>
        </div>
      </section>
    </div>
  );
};

export default Index;
