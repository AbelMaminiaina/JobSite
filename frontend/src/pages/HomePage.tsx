import { useState } from 'react'
import SearchBar from '../components/SearchBar'
import JobList from '../components/JobList'

function HomePage() {
  const [searchQuery, setSearchQuery] = useState('')
  const [location, setLocation] = useState('')

  return (
    <div>
      <SearchBar
        searchQuery={searchQuery}
        setSearchQuery={setSearchQuery}
        location={location}
        setLocation={setLocation}
      />
      <JobList searchQuery={searchQuery} location={location} />
    </div>
  )
}

export default HomePage
