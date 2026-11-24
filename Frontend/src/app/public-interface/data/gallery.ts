export interface GalleryAlbum {
  slug: string;
  title: string;
  photoCount: number;
  fileExtension: string;
}

export const GALLERY_ALBUMS: GalleryAlbum[] = [
  { slug: 'placeholder-1', title: 'placeholder-1', photoCount: 6, fileExtension: 'jpg' },
  { slug: 'placeholder-2', title: 'placeholder-2', photoCount: 12, fileExtension: 'jpg' },
  { slug: 'placeholder-3', title: 'placeholder-3', photoCount: 18, fileExtension: 'jpg' },
];

export const PHOTOS_PER_PAGE = 50;

export function findAlbum(slug: string): GalleryAlbum | undefined {
  return GALLERY_ALBUMS.find(album => album.slug === slug);
}

export function albumCoverPath(album: GalleryAlbum): string {
  return `images/gallery/${album.slug}/cover.${album.fileExtension}`;
}

export function albumPhotoPath(album: GalleryAlbum, index: number): string {
  return `images/gallery/${album.slug}/${index}.${album.fileExtension}`;
}
