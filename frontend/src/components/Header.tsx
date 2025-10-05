import { Search, Bell, User } from 'lucide-react'

const Header = () => {
  return (
    <header className="bg-white border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16">
          <div className="flex items-center space-x-8">
            <h1 className="text-2xl font-bold text-teal-600">JobSite</h1>
            <nav className="hidden md:flex space-x-6">
              <a href="#" className="text-teal-600 font-medium border-b-2 border-teal-600 pb-1">
                Emplois
              </a>
              <a href="#" className="text-gray-700 hover:text-gray-900">
                Entreprises
              </a>
              <a href="#" className="text-gray-700 hover:text-gray-900">
                Salaires
              </a>
            </nav>
          </div>
          <div className="flex items-center space-x-4">
            <button className="p-2 hover:bg-gray-100 rounded-full">
              <Search size={20} />
            </button>
            <button className="p-2 hover:bg-gray-100 rounded-full">
              <Bell size={20} />
            </button>
            <button className="p-2 hover:bg-gray-100 rounded-full">
              <User size={20} />
            </button>
          </div>
        </div>
      </div>
    </header>
  )
}

export default Header
