import { Search, MapPin, Star } from 'lucide-react'

interface SearchBarProps {
  searchQuery: string
  setSearchQuery: (query: string) => void
  location: string
  setLocation: (location: string) => void
}

const SearchBar = ({ searchQuery, setSearchQuery, location, setLocation }: SearchBarProps) => {
  return (
    <div className="bg-white border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
        <div className="flex flex-col md:flex-row gap-4">
          <div className="flex-1 relative">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400" size={20} />
            <input
              type="text"
              placeholder="Trouvez l'emploi idéal"
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full pl-10 pr-4 py-3 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-teal-500"
            />
          </div>
          <div className="flex-1 relative">
            <MapPin className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400" size={20} />
            <input
              type="text"
              placeholder="Ville, dépt., code postal ou « télétravail »"
              value={location}
              onChange={(e) => setLocation(e.target.value)}
              className="w-full pl-10 pr-4 py-3 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-teal-500"
            />
          </div>
        </div>
        <div className="flex items-center justify-center mt-6 space-x-8">
          <button className="flex items-center space-x-2 text-gray-700 hover:text-gray-900 pb-2 border-b-2 border-teal-600">
            <Star size={18} />
            <span className="font-medium">Pour vous</span>
          </button>
          <button className="text-gray-600 hover:text-gray-900 pb-2">
            Rechercher
          </button>
        </div>
      </div>
    </div>
  )
}

export default SearchBar
