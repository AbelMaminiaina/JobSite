import { useParams, useNavigate } from 'react-router-dom'
import { ArrowLeft } from 'lucide-react'
import JobDetail from '../components/JobDetail'

// Mock data - à remplacer par un fetch API
const mockJobs = [
  {
    id: '1',
    company: 'TechCorp',
    logo: 'TC',
    rating: 4.5,
    title: 'Développeur Full Stack',
    location: 'Paris',
    salary: '45k - 60k €',
    easyApply: true,
    sponsored: false,
    postedTime: 'Il y a 2 jours'
  },
  {
    id: '2',
    company: 'StartupXYZ',
    logo: 'SX',
    rating: 4.2,
    title: 'Développeur Frontend React',
    location: 'Lyon',
    salary: '40k - 55k €',
    easyApply: true,
    sponsored: true,
    postedTime: 'Il y a 5 jours'
  }
]

function JobDetailPage() {
  const { id } = useParams()
  const navigate = useNavigate()

  const job = mockJobs.find(j => j.id === id)

  if (!job) {
    return (
      <div className="container mx-auto px-4 py-8">
        <button
          onClick={() => navigate('/')}
          className="flex items-center space-x-2 text-gray-600 hover:text-gray-900 mb-4"
        >
          <ArrowLeft size={20} />
          <span>Retour</span>
        </button>
        <p className="text-gray-600">Job not found</p>
      </div>
    )
  }

  return (
    <div className="container mx-auto px-4 py-8">
      <button
        onClick={() => navigate('/')}
        className="flex items-center space-x-2 text-gray-600 hover:text-gray-900 mb-4"
      >
        <ArrowLeft size={20} />
        <span>Retour aux résultats</span>
      </button>
      <JobDetail job={job} />
    </div>
  )
}

export default JobDetailPage
